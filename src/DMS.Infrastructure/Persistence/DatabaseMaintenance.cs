using System.Data;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Persistence;

/// <summary>
/// DentFlowDb was created with EnsureCreated, which never alters an existing database.
/// This repairs missing columns, shortens business keys so they can be indexed, and adds
/// foreign keys where the stored values already match a parent row.
/// </summary>
public static class DatabaseMaintenance
{
    private static readonly Regex SafeName = new("^[A-Za-z][A-Za-z0-9_]*$", RegexOptions.Compiled);

    private static readonly HashSet<string> PatientHeaderChildren = new(StringComparer.OrdinalIgnoreCase)
    {
        "PatientAllergies",
        "PatientMedications",
        "PatientMedicalHistories",
        "PatientContacts",
        "EmergencyContacts"
    };

    private static readonly (string Child, string Column, string Parent)[] ForeignKeys =
    {
        ("Appointments", "PatientId", "Patients"),
        ("Appointments", "BranchId", "Branches"),
        ("Encounters", "PatientId", "Patients"),
        ("Encounters", "BranchId", "Branches"),
        ("Invoices", "PatientId", "Patients"),
        ("Invoices", "BranchId", "Branches"),
        ("Payments", "PatientId", "Patients"),
        ("Payments", "InvoiceId", "Invoices"),
        ("Prescriptions", "PatientId", "Patients"),
        ("TreatmentPlans", "PatientId", "Patients"),
        ("ToothCharts", "PatientId", "Patients"),
        ("InvoiceItems", "InvoiceId", "Invoices"),
        ("PrescriptionItems", "PrescriptionId", "Prescriptions"),
        ("TreatmentPlanItems", "TreatmentPlanId", "TreatmentPlans"),
        ("PaymentAllocations", "PaymentId", "Payments"),
        ("PaymentAllocations", "InvoiceId", "Invoices"),
        ("PatientAllergies", "PatientId", "Patients"),
        ("PatientMedications", "PatientId", "Patients"),
        ("PatientMedicalHistories", "PatientId", "Patients"),
        ("PatientContacts", "PatientId", "Patients"),
        ("EmergencyContacts", "PatientId", "Patients"),
        ("ClinicalNotes", "PatientId", "Patients"),
        ("ClinicalNotes", "EncounterId", "Encounters"),
        ("ClinicalDiagnoses", "PatientId", "Patients"),
        ("ClinicalDiagnoses", "EncounterId", "Encounters"),
        ("ToothSurfaceFindings", "PatientId", "Patients"),
        ("ImagingStudies", "PatientId", "Patients"),
        ("CompletedProcedures", "PatientId", "Patients"),
        ("CompletedProcedures", "EncounterId", "Encounters"),
        ("InventoryBatches", "InventoryItemId", "InventoryItems"),
        ("PurchaseOrderItems", "PurchaseOrderId", "PurchaseOrders"),
    };

    public static async Task PrepareAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        if (!db.Database.IsRelational())
        {
            return;
        }

        await CreateMissingTablesAsync(db, logger, ct);
        await AddMissingColumnsAsync(db, logger, ct);
        await WidenNvarcharAsync(db, logger, "SpecialInstruction", "Instruction", 4000, ct);
        await CopyPatientColumnNamesAsync(db, logger, ct);
        await FillRequiredNullsAsync(db, logger, ct);
        await NarrowBusinessKeysAsync(db, logger, ct);
        await ConvertPatientIdsToHeaderIdAsync(db, logger, ct);
    }

    public static async Task AddForeignKeysAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        if (!db.Database.IsRelational())
        {
            return;
        }

        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        foreach (var (child, column, parent) in ForeignKeys)
        {
            if (!SafeName.IsMatch(child) || !SafeName.IsMatch(column) || !SafeName.IsMatch(parent))
            {
                continue;
            }

            if (column == "PatientId" && parent == "Patients" && PatientHeaderChildren.Contains(child))
            {
                continue;
            }

            try
            {
                if (!await TableExistsAsync(connection, child, ct) || !await TableExistsAsync(connection, parent, ct))
                {
                    continue;
                }

                if (!await ColumnExistsAsync(connection, child, column, ct) || !await ColumnExistsAsync(connection, parent, "Key", ct))
                {
                    continue;
                }

                var constraint = $"FK_{child}_{parent}_{column}";
                if (await ForeignKeyExistsAsync(connection, constraint, ct))
                {
                    continue;
                }

                if (!await EnsureNvarchar64Async(connection, parent, "Key", forceNotNull: true, logger, ct))
                {
                    continue;
                }

                if (!await EnsureNvarchar64Async(connection, child, column, forceNotNull: false, logger, ct))
                {
                    continue;
                }

                var orphans = await ScalarLongAsync(connection, $"""
                    SELECT COUNT(*) FROM [{child}] c
                    WHERE c.[{column}] IS NOT NULL
                      AND NOT EXISTS (SELECT 1 FROM [{parent}] p WHERE p.[Key] = c.[{column}]);
                    """, ct);
                if (orphans > 0)
                {
                    logger.LogWarning("Skipped {Constraint}: {Orphans} rows point at a missing {Parent}", constraint, orphans, parent);
                    continue;
                }

                if (!await UniqueIndexExistsAsync(connection, parent, ct))
                {
                    var duplicates = await ScalarLongAsync(connection, $"""
                        SELECT COUNT(*) FROM (
                            SELECT [Key] FROM [{parent}] GROUP BY [Key] HAVING COUNT(*) > 1
                        ) d;
                        """, ct);
                    if (duplicates > 0)
                    {
                        logger.LogWarning("Skipped unique index on {Parent}: {Count} duplicate keys", parent, duplicates);
                        continue;
                    }

                    await ExecuteAsync(connection, $"""
                        CREATE UNIQUE INDEX [UX_{parent}_Key] ON [{parent}]([Key]);
                        """, ct);
                }

                await ExecuteAsync(connection, $"""
                    ALTER TABLE [{child}] WITH CHECK
                    ADD CONSTRAINT [{constraint}] FOREIGN KEY ([{column}]) REFERENCES [{parent}]([Key]);
                    """, ct);
                logger.LogInformation("Added foreign key {Constraint}", constraint);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not add foreign key from {Child}.{Column} to {Parent}", child, column, parent);
            }
        }

        await AddPatientIdForeignKeysAsync(db, logger, ct);
    }

    private static async Task ConvertPatientIdsToHeaderIdAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        var tables = new List<string>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT TABLE_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'PatientId'
                  AND DATA_TYPE IN ('nvarchar', 'varchar', 'nchar', 'char')
                  AND TABLE_SCHEMA = 'dbo'
                  AND TABLE_NAME IN ('PatientAllergies', 'PatientMedications', 'PatientMedicalHistories', 'PatientContacts', 'EmergencyContacts');
                """;
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                tables.Add(reader.GetString(0));
            }
        }

        foreach (var table in tables)
        {
            if (!SafeName.IsMatch(table))
            {
                continue;
            }

            try
            {
                await ExecuteAsync(connection, $"""
                    DECLARE @sql nvarchar(max) = N'';
                    SELECT @sql = @sql + N'ALTER TABLE [dbo].[{table}] DROP CONSTRAINT [' + fk.name + N'];'
                    FROM sys.foreign_keys fk
                    JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
                    JOIN sys.columns c ON c.object_id = fkc.parent_object_id AND c.column_id = fkc.parent_column_id
                    WHERE fk.parent_object_id = OBJECT_ID(N'dbo.{table}') AND c.name = N'PatientId';
                    IF LEN(@sql) > 0 EXEC sp_executesql @sql;

                    SET @sql = N'';
                    SELECT @sql = @sql + N'DROP INDEX [' + i.name + N'] ON [dbo].[{table}];'
                    FROM sys.indexes i
                    JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
                    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                    WHERE i.object_id = OBJECT_ID(N'dbo.{table}') AND c.name = N'PatientId' AND i.is_primary_key = 0 AND i.is_unique_constraint = 0 AND i.name IS NOT NULL
                    GROUP BY i.name;
                    IF LEN(@sql) > 0 EXEC sp_executesql @sql;

                    SET @sql = N'';
                    SELECT @sql = @sql + N'ALTER TABLE [dbo].[{table}] DROP CONSTRAINT [' + dc.name + N'];'
                    FROM sys.default_constraints dc
                    JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.{table}') AND c.name = N'PatientId';
                    IF LEN(@sql) > 0 EXEC sp_executesql @sql;

                    IF COL_LENGTH(N'dbo.{table}', N'PatientIdInt') IS NULL
                        ALTER TABLE [dbo].[{table}] ADD [PatientIdInt] int NULL;

                    EXEC sp_executesql N'
                        UPDATE c
                        SET PatientIdInt = p.Id
                        FROM [dbo].[{table}] c
                        INNER JOIN [dbo].[Patients] p ON p.[Key] = c.PatientId
                        WHERE c.PatientIdInt IS NULL;

                        UPDATE c
                        SET PatientIdInt = p.Id
                        FROM [dbo].[{table}] c
                        INNER JOIN [dbo].[Patients] p ON p.Id = TRY_CAST(c.PatientId AS int)
                        WHERE c.PatientIdInt IS NULL;';

                    ALTER TABLE [dbo].[{table}] DROP COLUMN [PatientId];
                    EXEC sp_rename N'dbo.{table}.PatientIdInt', N'PatientId', N'COLUMN';
                    """, ct);
                logger.LogInformation("Stored {Table}.PatientId as Patients.Id", table);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not convert {Table}.PatientId to Patients.Id", table);
            }
        }
    }

    private static async Task AddPatientIdForeignKeysAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        var tables = new List<string>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT TABLE_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE COLUMN_NAME = 'PatientId' AND DATA_TYPE = 'int' AND TABLE_SCHEMA = 'dbo'
                  AND TABLE_NAME IN ('PatientAllergies', 'PatientMedications', 'PatientMedicalHistories', 'PatientContacts', 'EmergencyContacts');
                """;
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                tables.Add(reader.GetString(0));
            }
        }

        foreach (var table in tables)
        {
            if (!SafeName.IsMatch(table))
            {
                continue;
            }

            var constraint = $"FK_{table}_Patients_PatientId";
            try
            {
                if (await ForeignKeyExistsAsync(connection, constraint, ct))
                {
                    continue;
                }

                var orphans = await ScalarLongAsync(connection, $"""
                    SELECT COUNT(*) FROM [dbo].[{table}] c
                    WHERE c.[PatientId] IS NOT NULL
                      AND NOT EXISTS (SELECT 1 FROM [dbo].[Patients] p WHERE p.[Id] = c.[PatientId]);
                    """, ct);
                if (orphans > 0)
                {
                    logger.LogWarning("Skipped {Constraint}: {Orphans} rows point at a missing patient", constraint, orphans);
                    continue;
                }

                await ExecuteAsync(connection, $"""
                    ALTER TABLE [dbo].[{table}] WITH CHECK
                    ADD CONSTRAINT [{constraint}] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[Patients]([Id]);
                    """, ct);
                logger.LogInformation("Added foreign key {Constraint}", constraint);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not add foreign key from {Table}.PatientId to Patients.Id", table);
            }
        }
    }

    private static async Task CreateMissingTablesAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        foreach (var entity in db.Model.GetEntityTypes())
        {
            if (entity.IsOwned())
            {
                continue;
            }

            var store = StoreObjectIdentifier.Create(entity, StoreObjectType.Table);
            if (store is null)
            {
                continue;
            }

            var table = store.Value.Name;
            var schema = store.Value.Schema ?? "dbo";
            if (!SafeName.IsMatch(table) || !SafeName.IsMatch(schema))
            {
                continue;
            }

            if (await TableExistsAsync(connection, table, ct))
            {
                continue;
            }

            var columns = new List<string>();
            var primary = new List<string>();
            foreach (var property in entity.GetProperties())
            {
                var column = property.GetColumnName(store.Value);
                if (column is null || !SafeName.IsMatch(column))
                {
                    continue;
                }

                var clr = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                var storeType = property.GetRelationalTypeMapping()?.StoreType ?? clr switch
                {
                    _ when clr == typeof(int) || clr == typeof(long) || clr == typeof(short) => "int",
                    _ when clr == typeof(bool) => "bit",
                    _ when clr == typeof(decimal) || clr == typeof(double) || clr == typeof(float) => "decimal(18,2)",
                    _ when clr == typeof(DateTime) => "datetime2",
                    _ => "nvarchar(max)"
                };
                if (!Regex.IsMatch(storeType, "^[A-Za-z0-9(), ]+$"))
                {
                    continue;
                }

                var identity = property.IsPrimaryKey()
                    && property.ValueGenerated == ValueGenerated.OnAdd
                    && clr == typeof(int)
                    ? " IDENTITY(1,1)"
                    : "";
                var nullSql = property.IsNullable ? "NULL" : "NOT NULL";
                columns.Add($"[{column}] {storeType}{identity} {nullSql}");
                if (property.IsPrimaryKey())
                {
                    primary.Add($"[{column}]");
                }
            }

            if (columns.Count == 0 || primary.Count == 0)
            {
                continue;
            }

            var sql = $"""
                CREATE TABLE [{schema}].[{table}] (
                    {string.Join(", ", columns)},
                    CONSTRAINT [PK_{table}] PRIMARY KEY ({string.Join(", ", primary)})
                );
                """;
            try
            {
                await ExecuteAsync(connection, sql, ct);
                logger.LogInformation("Created table {Table}", table);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not create {Table}", table);
            }
        }
    }

    private static async Task AddMissingColumnsAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        foreach (var entity in db.Model.GetEntityTypes())
        {
            var store = StoreObjectIdentifier.Create(entity, StoreObjectType.Table);
            if (store is null)
            {
                continue;
            }

            var table = store.Value.Name;
            var schema = store.Value.Schema ?? "dbo";
            if (!SafeName.IsMatch(table) || !SafeName.IsMatch(schema))
            {
                continue;
            }

            foreach (var property in entity.GetProperties())
            {
                if (property.IsPrimaryKey())
                {
                    continue;
                }

                var column = property.GetColumnName(store.Value);
                var storeType = property.GetRelationalTypeMapping()?.StoreType;
                if (column is null || storeType is null || !SafeName.IsMatch(column))
                {
                    continue;
                }

                if (storeType.Contains("identity", StringComparison.OrdinalIgnoreCase)
                    || storeType.Contains("rowversion", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                try
                {
                    await db.Database.ExecuteSqlRawAsync($"""
                        IF OBJECT_ID(N'[{schema}].[{table}]', N'U') IS NOT NULL
                           AND COL_LENGTH(N'{schema}.{table}', N'{column}') IS NULL
                            ALTER TABLE [{schema}].[{table}] ADD [{column}] {storeType} NULL;
                        """, ct);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Could not add {Schema}.{Table}.{Column}", schema, table, column);
                }
            }
        }
    }

    private static async Task CopyPatientColumnNamesAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        if (!await TableExistsAsync(connection, "Patients", ct))
        {
            return;
        }

        var copies = new (string From, string To)[]
        {
            ("NationalId", "NationalIdOrPassport"),
            ("Address", "AddressStreet"),
            ("City", "AddressCity"),
            ("District", "AddressState"),
            ("PostalCode", "AddressPostalCode"),
            ("EmergencyContactRelationship", "EmergencyContactRelation"),
        };

        foreach (var (from, to) in copies)
        {
            if (!await ColumnExistsAsync(connection, "Patients", from, ct) || !await ColumnExistsAsync(connection, "Patients", to, ct))
            {
                continue;
            }

            try
            {
                await ExecuteAsync(connection, $"""
                    UPDATE [Patients]
                    SET [{to}] = [{from}]
                    WHERE ([{to}] IS NULL OR [{to}] = '')
                      AND [{from}] IS NOT NULL
                      AND [{from}] <> '';
                    """, ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not copy Patients.{From} into Patients.{To}", from, to);
            }
        }

        if (await ColumnExistsAsync(connection, "Patients", "MaritalStatus", ct))
        {
            await ExecuteAsync(connection, """
                UPDATE [Patients] SET [MaritalStatus] = 'Single' WHERE [MaritalStatus] IS NULL OR [MaritalStatus] = '';
                """, ct);
        }

        if (await ColumnExistsAsync(connection, "Patients", "AddressCountry", ct))
        {
            await ExecuteAsync(connection, """
                UPDATE [Patients] SET [AddressCountry] = 'Sri Lanka' WHERE [AddressCountry] IS NULL OR [AddressCountry] = '';
                """, ct);
        }

        if (await ColumnExistsAsync(connection, "Patients", "ChronicConditions", ct))
        {
            await ExecuteAsync(connection, """
                UPDATE [Patients] SET [ChronicConditions] = '[]' WHERE [ChronicConditions] IS NULL OR [ChronicConditions] = '';
                """, ct);
        }
    }

    private static async Task FillRequiredNullsAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        foreach (var entity in db.Model.GetEntityTypes())
        {
            var store = StoreObjectIdentifier.Create(entity, StoreObjectType.Table);
            if (store is null)
            {
                continue;
            }

            var table = store.Value.Name;
            var schema = store.Value.Schema ?? "dbo";
            if (!SafeName.IsMatch(table) || !SafeName.IsMatch(schema))
            {
                continue;
            }

            foreach (var property in entity.GetProperties())
            {
                if (property.IsNullable || property.IsPrimaryKey())
                {
                    continue;
                }

                var column = property.GetColumnName(store.Value);
                if (column is null || !SafeName.IsMatch(column))
                {
                    continue;
                }

                var assignment = property.ClrType switch
                {
                    var t when t == typeof(string) => $"[{column}] = ''",
                    var t when t == typeof(bool) => $"[{column}] = 0",
                    var t when t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(decimal) || t == typeof(double) || t == typeof(float) => $"[{column}] = 0",
                    var t when t == typeof(DateTime) => $"[{column}] = SYSUTCDATETIME()",
                    _ => null
                };
                if (assignment is null)
                {
                    continue;
                }

                try
                {
                    await ExecuteAsync(connection, $"""
                        IF COL_LENGTH(N'{schema}.{table}', N'{column}') IS NOT NULL
                            UPDATE [{schema}].[{table}] SET {assignment} WHERE [{column}] IS NULL;
                        """, ct);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Could not fill nulls in {Table}.{Column}", table, column);
                }
            }
        }
    }

    private static async Task NarrowBusinessKeysAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        var tables = new List<string>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                SELECT t.name
                FROM sys.tables t
                JOIN sys.columns c ON c.object_id = t.object_id
                JOIN sys.types ty ON ty.user_type_id = c.user_type_id
                WHERE c.name = 'Key' AND ty.name = 'nvarchar' AND c.max_length = -1
                """;
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                tables.Add(reader.GetString(0));
            }
        }

        foreach (var table in tables)
        {
            if (!SafeName.IsMatch(table))
            {
                continue;
            }

            try
            {
                await EnsureNvarchar64Async(connection, table, "Key", forceNotNull: true, logger, ct);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not narrow {Table}.Key", table);
            }
        }
    }

    private static async Task<bool> EnsureNvarchar64Async(
        System.Data.Common.DbConnection connection,
        string table,
        string column,
        bool forceNotNull,
        ILogger logger,
        CancellationToken ct)
    {
        var length = await ScalarLongAsync(connection, $"""
            SELECT ISNULL(CHARACTER_MAXIMUM_LENGTH, -1)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '{table}' AND COLUMN_NAME = '{column}';
            """, ct);

        // nvarchar(max) is -1 and cannot be a foreign-key target. A bounded
        // nvarchar of 450 characters or fewer is already indexable.
        if (length is > 0 and <= 450)
        {
            return true;
        }

        var longest = await ScalarLongAsync(connection, $"""
            SELECT ISNULL(MAX(LEN([{column}])), 0) FROM [{table}];
            """, ct);
        if (longest > 64)
        {
            logger.LogWarning("{Table}.{Column} has a value longer than 64 characters, so it was left unchanged", table, column);
            return false;
        }

        var nulls = await ScalarLongAsync(connection, $"""
            SELECT COUNT(*) FROM [{table}] WHERE [{column}] IS NULL;
            """, ct);
        var notNull = forceNotNull || nulls == 0;
        if (forceNotNull && nulls > 0)
        {
            logger.LogWarning("{Table}.{Column} contains nulls and was not marked required", table, column);
            return false;
        }

        var nullSql = notNull ? "NOT NULL" : "NULL";
        await ExecuteAsync(connection, $"""
            ALTER TABLE [{table}] ALTER COLUMN [{column}] nvarchar(64) {nullSql};
            """, ct);
        return true;
    }

    private static async Task WidenNvarcharAsync(ApplicationDbContext db, ILogger logger, string table, string column, int target, CancellationToken ct)
    {
        if (!SafeName.IsMatch(table) || !SafeName.IsMatch(column) || target < 1)
        {
            return;
        }

        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        if (!await TableExistsAsync(connection, table, ct) || !await ColumnExistsAsync(connection, table, column, ct))
        {
            return;
        }

        var length = await ScalarLongAsync(connection, $"""
            SELECT ISNULL(CHARACTER_MAXIMUM_LENGTH, -1)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '{table}' AND COLUMN_NAME = '{column}';
            """, ct);
        if (length < 0 || length >= target)
        {
            return;
        }

        await ExecuteAsync(connection, $"""
            ALTER TABLE [{table}] ALTER COLUMN [{column}] nvarchar({target}) NULL;
            """, ct);
        logger.LogInformation("Widened {Table}.{Column} to nvarchar({Length})", table, column, target);
    }

    private static async Task<bool> TableExistsAsync(System.Data.Common.DbConnection connection, string table, CancellationToken ct)
    {
        return await ScalarLongAsync(connection, $"""
            SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '{table}';
            """, ct) > 0;
    }

    private static async Task<bool> ColumnExistsAsync(System.Data.Common.DbConnection connection, string table, string column, CancellationToken ct)
    {
        return await ScalarLongAsync(connection, $"""
            SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = '{table}' AND COLUMN_NAME = '{column}';
            """, ct) > 0;
    }

    private static async Task<bool> ForeignKeyExistsAsync(System.Data.Common.DbConnection connection, string name, CancellationToken ct)
    {
        return await ScalarLongAsync(connection, $"""
            SELECT COUNT(*) FROM sys.foreign_keys WHERE name = '{name}';
            """, ct) > 0;
    }

    private static async Task<bool> UniqueIndexExistsAsync(System.Data.Common.DbConnection connection, string table, CancellationToken ct)
    {
        return await ScalarLongAsync(connection, $"""
            SELECT COUNT(*) FROM sys.indexes
            WHERE name = 'UX_{table}_Key' AND object_id = OBJECT_ID('dbo.{table}');
            """, ct) > 0;
    }

    private static async Task<long> ScalarLongAsync(System.Data.Common.DbConnection connection, string sql, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var value = await command.ExecuteScalarAsync(ct);
        return value is null or DBNull ? 0 : Convert.ToInt64(value);
    }

    private static async Task ExecuteAsync(System.Data.Common.DbConnection connection, string sql, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(ct);
    }
}
