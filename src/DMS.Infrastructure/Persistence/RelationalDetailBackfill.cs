using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DMS.Domain.Common;
using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Persistence;

/// <summary>
/// Copies detail that was stored only as JSON on the parent row into the child tables.
/// Existing child rows for a parent are left alone.
/// </summary>
public static class RelationalDetailBackfill
{
    public static async Task ApplyAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct = default)
    {
        var added = 0;
        added += await SaveStepAsync(db, logger, "patients", BackfillPatientsAsync, ct);
        added += await SaveStepAsync(db, logger, "invoices", BackfillInvoicesAsync, ct);
        added += await SaveStepAsync(db, logger, "prescriptions", BackfillPrescriptionsAsync, ct);
        added += await SaveStepAsync(db, logger, "treatment plans", BackfillTreatmentPlansAsync, ct);
        added += await SaveStepAsync(db, logger, "payments", BackfillPaymentsAsync, ct);
        added += await SaveStepAsync(db, logger, "encounters", BackfillEncountersAsync, ct);
        added += await SaveStepAsync(db, logger, "charts", BackfillChartsAsync, ct);
        added += await SaveStepAsync(db, logger, "documents", BackfillDocumentsAsync, ct);
        added += await SaveStepAsync(db, logger, "appointments", BackfillAppointmentsAsync, ct);
        added += await SaveStepAsync(db, logger, "inventory", BackfillInventoryAsync, ct);
        added += await SaveStepAsync(db, logger, "purchase orders", BackfillPurchaseOrdersAsync, ct);

        if (added > 0)
        {
            logger.LogInformation("Backfilled {Count} relational detail rows", added);
        }
    }

    private static async Task<int> SaveStepAsync(
        ApplicationDbContext db,
        ILogger logger,
        string name,
        Func<ApplicationDbContext, CancellationToken, Task<int>> step,
        CancellationToken ct)
    {
        try
        {
            var added = await step(db, ct);
            if (added > 0)
            {
                await db.SaveChangesAsync(ct);
            }

            return added;
        }
        catch (Exception ex)
        {
            db.ChangeTracker.Clear();
            logger.LogWarning(ex, "Relational detail backfill for {Step} did not finish. That step was left unchanged.", name);
            return 0;
        }
    }

    private static async Task<int> BackfillPatientsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var allergyPatients = await db.PatientAllergies.Select(a => a.PatientId).Distinct().ToListAsync(ct);
        var diagnosisPatients = await db.PatientMedicalHistories.Select(a => a.PatientId).Distinct().ToListAsync(ct);
        var medicationPatients = await db.PatientMedications.Select(a => a.PatientId).Distinct().ToListAsync(ct);
        var contactPatients = await db.PatientContacts.Select(a => a.PatientId).Distinct().ToListAsync(ct);
        var emergencyPatients = await db.EmergencyContacts.Select(a => a.PatientId).Distinct().ToListAsync(ct);
        var patients = await db.Patients.AsNoTracking().ToListAsync(ct);
        var added = 0;

        foreach (var patient in patients)
        {
            if (!allergyPatients.Contains(patient.Id))
            {
                foreach (var item in ReadArray(patient.AllergiesJson))
                {
                    var name = Text(item, "allergen", "name", "allergy") ;
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    db.PatientAllergies.Add(New<PatientAllergy>(row =>
                    {
                        row.PatientId = patient.Id;
                        row.Allergen = Clip(name, 256);
                        row.Category = Clip(Text(item, "category") is { Length: > 0 } category ? category : "Drug", 128);
                        row.ReactionType = Clip(Text(item, "reaction", "reactionType") is { Length: > 0 } reaction ? reaction : "Unknown", 128);
                        row.Severity = Clip(Text(item, "severity") is { Length: > 0 } severity ? severity : "Unknown", 64);
                    }));
                    added++;
                }
            }

            if (!diagnosisPatients.Contains(patient.Id))
            {
                foreach (var item in ReadArray(patient.ChronicConditions))
                {
                    var name = Text(item, "conditionName", "diagnosisName", "name", "diagnosis");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    db.PatientMedicalHistories.Add(New<PatientMedicalHistory>(row =>
                    {
                        row.PatientId = patient.Id;
                        row.ConditionName = Clip(name, 200);
                        row.Category = "Diagnosis";
                        row.Status = "Active";
                        row.Severity = "Unknown";
                    }));
                    added++;
                }
            }

            if (!medicationPatients.Contains(patient.Id))
            {
                foreach (var item in ReadArray(patient.MedicationsJson))
                {
                    var name = Text(item, "medicationName", "name", "drug");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    db.PatientMedications.Add(New<PatientMedication>(row =>
                    {
                        row.PatientId = patient.Id;
                        row.MedicationName = Clip(name, 256);
                        row.Dosage = Clip(Text(item, "dosage", "dose"), 128);
                        row.Frequency = Clip(Text(item, "frequency"), 128);
                        row.IsActive = true;
                    }));
                    added++;
                }
            }

            if (!contactPatients.Contains(patient.Id))
            {
                if (!string.IsNullOrWhiteSpace(patient.Phone))
                {
                    db.PatientContacts.Add(New<PatientContact>(row =>
                    {
                        row.PatientId = patient.Id;
                        row.ContactType = "Mobile";
                        row.Value = patient.Phone;
                        row.IsPrimary = true;
                    }));
                    added++;
                }

                if (!string.IsNullOrWhiteSpace(patient.Email))
                {
                    db.PatientContacts.Add(New<PatientContact>(row =>
                    {
                        row.PatientId = patient.Id;
                        row.ContactType = "Email";
                        row.Value = patient.Email;
                        row.IsPrimary = false;
                    }));
                    added++;
                }
            }

            if (!emergencyPatients.Contains(patient.Id) && !string.IsNullOrWhiteSpace(patient.EmergencyContactName))
            {
                db.EmergencyContacts.Add(New<EmergencyContact>(row =>
                {
                    row.PatientId = patient.Id;
                    row.FullName = patient.EmergencyContactName;
                    row.Relationship = string.IsNullOrWhiteSpace(patient.EmergencyContactRelationship) ? "Other" : patient.EmergencyContactRelationship;
                    row.Phone = patient.EmergencyContactPhone ?? string.Empty;
                    row.IsPrimary = true;
                }));
                added++;
            }
        }

        return added;
    }

    private static async Task<int> BackfillInvoicesAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.InvoiceItems.Select(i => i.InvoiceId).Distinct().ToListAsync(ct);
        var invoices = await db.Invoices.AsNoTracking().Where(i => i.ItemsJson != "[]").ToListAsync(ct);
        var added = 0;
        foreach (var invoice in invoices)
        {
            if (existing.Contains(invoice.Key)) continue;
            foreach (var item in ReadArray(invoice.ItemsJson))
            {
                var description = Text(item, "description", "procedureName", "name");
                if (string.IsNullOrWhiteSpace(description)) continue;
                db.InvoiceItems.Add(New<InvoiceItem>(row =>
                {
                    row.Key = Text(item, "id") is { Length: > 0 } id ? Clip(id, 120) : row.Key;
                    row.InvoiceId = invoice.Key;
                    row.ProcedureCode = Clip(Text(item, "procedureCode", "code"), 64);
                    row.Description = description;
                    row.ToothNumber = IntOrNull(item, "toothNumber");
                    row.ToothSurfaces = Clip(Text(item, "toothSurfaces", "surfaces"), 64);
                    row.UnitPrice = Dec(item, "unitPrice", "fee");
                    row.Quantity = IntOrNull(item, "quantity") ?? 1;
                    row.Discount = Dec(item, "discount");
                    row.Tax = Dec(item, "tax");
                    row.LineTotal = Dec(item, "lineTotal", "netFee", "total");
                }));
                added++;
            }
        }

        return added;
    }

    private static async Task<int> BackfillPrescriptionsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.PrescriptionItems.Select(i => i.PrescriptionId).Distinct().ToListAsync(ct);
        var prescriptions = await db.Prescriptions.AsNoTracking().Where(p => p.ItemsJson != "[]").ToListAsync(ct);
        var added = 0;
        foreach (var prescription in prescriptions)
        {
            if (existing.Contains(prescription.Key)) continue;
            foreach (var item in ReadArray(prescription.ItemsJson))
            {
                var drug = Text(item, "medicationName", "drugName", "name");
                if (string.IsNullOrWhiteSpace(drug)) continue;
                db.PrescriptionItems.Add(New<PrescriptionItem>(row =>
                {
                    row.PrescriptionId = prescription.Key;
                    row.DrugName = Clip(drug, 256);
                    row.Dosage = Clip(Text(item, "dose", "dosage"), 128);
                    row.Frequency = Clip(Text(item, "frequency"), 128);
                    row.Duration = Clip(Text(item, "duration"), 128);
                    row.Instructions = Text(item, "instructions");
                    row.Quantity = LeadingInt(Text(item, "quantity")) ?? 1;
                }));
                added++;
            }
        }

        return added;
    }

    private static async Task<int> BackfillTreatmentPlansAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.TreatmentPlanItems.Select(i => i.TreatmentPlanId).Distinct().ToListAsync(ct);
        var plans = await db.TreatmentPlans.AsNoTracking().Where(p => p.ItemsJson != "[]").ToListAsync(ct);
        var added = 0;
        foreach (var plan in plans)
        {
            if (existing.Contains(plan.Key)) continue;
            var order = 1;
            foreach (var item in ReadArray(plan.ItemsJson))
            {
                var name = Text(item, "procedureName", "description", "name");
                if (string.IsNullOrWhiteSpace(name)) continue;
                var sequence = order++;
                db.TreatmentPlanItems.Add(New<TreatmentPlanItem>(row =>
                {
                    row.TreatmentPlanId = plan.Key;
                    row.ProcedureCode = Clip(Text(item, "procedureCode", "code"), 64);
                    row.ProcedureName = Clip(name, 256);
                    row.ToothNumber = IntOrNull(item, "toothNumber");
                    row.ToothSurfaces = Clip(Text(item, "toothSurfaces", "surfaces"), 64);
                    row.Fee = Dec(item, "fee", "unitPrice", "lineTotal");
                    row.Discount = Dec(item, "discount");
                    row.NetFee = Dec(item, "netFee", "lineTotal", "patientDue");
                    row.Status = Clip(Text(item, "status") is { Length: > 0 } status ? status : "Proposed", 64);
                    row.SequenceOrder = sequence;
                }));
                added++;
            }
        }

        return added;
    }

    private static async Task<int> BackfillPaymentsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var allocated = await db.PaymentAllocations.Select(a => a.PaymentId).Distinct().ToListAsync(ct);
        var refunded = await db.Refunds.Select(r => r.PaymentId).Distinct().ToListAsync(ct);
        var payments = await db.Payments.AsNoTracking().ToListAsync(ct);
        var added = 0;
        foreach (var payment in payments)
        {
            if (!string.IsNullOrWhiteSpace(payment.InvoiceId) && !allocated.Contains(payment.Key))
            {
                db.PaymentAllocations.Add(New<PaymentAllocation>(row =>
                {
                    row.PaymentId = payment.Key;
                    row.InvoiceId = payment.InvoiceId!;
                    row.InvoiceNumber = payment.InvoiceNumber ?? string.Empty;
                    row.Amount = payment.Amount;
                    row.AllocatedAt = DateTime.UtcNow;
                }));
                added++;
            }

            if (payment.TransactionType?.Contains("refund", StringComparison.OrdinalIgnoreCase) == true && !refunded.Contains(payment.Key))
            {
                db.Refunds.Add(New<Refund>(row =>
                {
                    row.RefundNumber = string.IsNullOrWhiteSpace(payment.ReceiptNumber) ? "RFD-" + payment.Key : payment.ReceiptNumber;
                    row.PaymentId = payment.Key;
                    row.InvoiceId = payment.InvoiceId;
                    row.PatientId = payment.PatientId;
                    row.PatientName = payment.PatientName ?? string.Empty;
                    row.Amount = payment.Amount;
                    row.Reason = payment.RefundReason ?? payment.Notes ?? "Recorded from payment transaction";
                    row.RefundMethod = payment.PaymentMethod;
                    row.ApprovedBy = payment.AuthorizedBy ?? payment.RecordedBy;
                    row.Status = "Completed";
                }));
                added++;
            }
        }

        return added;
    }

    private static async Task<int> BackfillEncountersAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var noted = await db.ClinicalNotes.Select(n => n.EncounterId).Distinct().ToListAsync(ct);
        var diagnosed = await db.ClinicalDiagnoses.Select(n => n.EncounterId).Distinct().ToListAsync(ct);
        var performed = await db.CompletedProcedures.Select(n => n.EncounterId).Distinct().ToListAsync(ct);
        var patients = (await db.Patients.Select(p => p.Key).ToListAsync(ct)).ToHashSet();
        var encounters = await db.Encounters.AsNoTracking().ToListAsync(ct);
        var added = 0;
        foreach (var encounter in encounters)
        {
            if (!patients.Contains(encounter.PatientId))
            {
                continue;
            }

            if (!noted.Contains(encounter.Key) &&
                (!string.IsNullOrWhiteSpace(encounter.ChiefComplaint) || !string.IsNullOrWhiteSpace(encounter.ExaminationNotes)))
            {
                db.ClinicalNotes.Add(New<ClinicalNote>(row =>
                {
                    row.EncounterId = encounter.Key;
                    row.PatientId = encounter.PatientId;
                    row.DentistId = encounter.DentistId;
                    row.DentistName = encounter.DentistName;
                    row.Subjective = encounter.ChiefComplaint;
                    row.Objective = encounter.ExaminationNotes;
                    row.Assessment = encounter.DentistAssessment ?? string.Empty;
                    row.Plan = encounter.PostOpInstructions;
                    row.IsSigned = encounter.IsSigned;
                }));
                added++;
            }

            if (!diagnosed.Contains(encounter.Key))
            {
                foreach (var item in ReadArray(encounter.DiagnosesJson))
                {
                    var name = Text(item, "diagnosisName", "name", "description");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    db.ClinicalDiagnoses.Add(New<ClinicalDiagnosis>(row =>
                    {
                        row.EncounterId = encounter.Key;
                        row.PatientId = encounter.PatientId;
                        row.Icd10Code = Clip(Text(item, "icd10Code", "icd10"), 64);
                        row.DiagnosisName = Clip(name, 256);
                        row.Category = Clip(Text(item, "category") is { Length: > 0 } category ? category : "Clinical", 128);
                        row.ToothNumber = IntOrNull(item, "toothNumber");
                    }));
                    added++;
                }
            }

            if (!performed.Contains(encounter.Key))
            {
                foreach (var item in ReadArray(encounter.ProceduresPerformedJson))
                {
                    var name = Text(item, "procedureName", "description", "name");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    db.CompletedProcedures.Add(New<CompletedProcedure>(row =>
                    {
                        row.EncounterId = encounter.Key;
                        row.PatientId = encounter.PatientId;
                        row.DentistId = encounter.DentistId;
                        row.DentistName = encounter.DentistName;
                        row.ProcedureCode = Clip(Text(item, "procedureCode", "code"), 64);
                        row.ProcedureName = Clip(name, 256);
                        row.ToothNumber = IntOrNull(item, "toothNumber");
                        row.Surfaces = Clip(Text(item, "surfaces", "toothSurfaces"), 64);
                        row.Fee = Dec(item, "fee", "lineTotal");
                    }));
                    added++;
                }
            }
        }

        return added;
    }

    private static async Task<int> BackfillChartsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.ToothSurfaceFindings.Select(f => f.ToothChartId).Distinct().ToListAsync(ct);
        var perioCharts = await db.PeriodontalExaminations.Select(p => p.ToothChartId).Distinct().ToListAsync(ct);
        var charts = await db.ToothCharts.AsNoTracking().ToListAsync(ct);
        var added = 0;
        foreach (var chart in charts)
        {
            var chartId = chart.Id.ToString(CultureInfo.InvariantCulture);
            if (existing.Contains(chartId)) continue;
            var items = ReadArray(chart.FindingsJson);
            if (items.Count == 0) items = ReadArray(chart.SurfacesJson);
            foreach (var item in items)
            {
                var surface = Text(item, "surface", "code");
                var condition = Text(item, "condition", "finding", "status");
                if (string.IsNullOrWhiteSpace(surface) && string.IsNullOrWhiteSpace(condition)) continue;
                db.ToothSurfaceFindings.Add(New<ToothSurfaceFinding>(row =>
                {
                    row.ToothChartId = chartId;
                    row.PatientId = chart.PatientId;
                    row.ToothNumber = chart.ToothNumber;
                    row.Surface = Clip(string.IsNullOrWhiteSpace(surface) ? "O" : surface, 32);
                    row.Condition = Clip(string.IsNullOrWhiteSpace(condition) ? "Noted" : condition, 128);
                    row.Notes = Text(item, "notes");
                }));
                added++;
            }

            if (!perioCharts.Contains(chartId)
                && !string.IsNullOrWhiteSpace(chart.PeriodontalDepthsJson)
                && chart.PeriodontalDepthsJson != "[]"
                && chart.PeriodontalDepthsJson != "{}")
            {
                db.PeriodontalExaminations.Add(New<PeriodontalExamination>(row =>
                {
                    row.ToothChartId = chartId;
                    row.PatientId = chart.PatientId;
                    row.ToothNumber = chart.ToothNumber;
                    row.MobilityGrade = chart.MobilityGrade ?? 0;
                    row.FurcationInvolvement = (chart.FurcationGrade ?? 0) > 0;
                    row.ProbingDepthMm = LeadingInt(chart.PeriodontalDepthsJson) ?? 0;
                }));
                added++;
            }
        }

        return added;
    }

    private static async Task<int> BackfillDocumentsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.ImagingStudies.Select(s => s.StorageUrl).ToListAsync(ct);
        var patients = (await db.Patients.Select(p => p.Key).ToListAsync(ct)).ToHashSet();
        var documents = await db.Documents.AsNoTracking().ToListAsync(ct);
        var added = 0;
        foreach (var document in documents)
        {
            if (!patients.Contains(document.PatientId))
            {
                continue;
            }

            var url = document.StoragePath ?? document.Url;
            if (string.IsNullOrWhiteSpace(url) || existing.Contains(url)) continue;
            db.ImagingStudies.Add(New<ImagingStudy>(row =>
            {
                row.PatientId = document.PatientId;
                row.EncounterId = document.EncounterId;
                row.Modality = Clip(string.IsNullOrWhiteSpace(document.Modality) ? document.Category : document.Modality, 64);
                row.ToothNumber = document.ToothNumber;
                row.StorageUrl = url;
                row.FindingsNotes = document.Notes;
                row.PerformedBy = document.UploaderName ?? "Clinic staff";
            }));
            added++;
        }

        return added;
    }

    private static async Task<int> BackfillAppointmentsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.AppointmentStatusHistories.Select(h => h.AppointmentId).Distinct().ToListAsync(ct);
        var appointments = await db.Appointments.AsNoTracking().ToListAsync(ct);
        var added = 0;
        foreach (var appointment in appointments)
        {
            if (existing.Contains(appointment.Key) || string.IsNullOrWhiteSpace(appointment.Status)) continue;
            db.AppointmentStatusHistories.Add(New<AppointmentStatusHistory>(row =>
            {
                row.AppointmentId = appointment.Key;
                row.PreviousStatus = string.Empty;
                row.NewStatus = Clip(appointment.Status, 64);
                row.ChangedBy = "Backfill";
                row.Reason = "Current status copied from the appointment";
            }));
            added++;
        }

        return added;
    }

    private static async Task<int> BackfillInventoryAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.InventoryBatches.Select(b => b.InventoryItemId).Distinct().ToListAsync(ct);
        var items = await db.InventoryItems.AsNoTracking().ToListAsync(ct);
        var added = 0;
        foreach (var item in items)
        {
            if (existing.Contains(item.Key) || string.IsNullOrWhiteSpace(item.BatchNumber)) continue;
            db.InventoryBatches.Add(New<InventoryBatch>(row =>
            {
                row.InventoryItemId = item.Key;
                row.BatchNumber = Clip(item.BatchNumber, 128);
                row.ExpiryDate = Clip(item.ExpiryDate, 64);
                row.QuantityOnHand = (int)item.CurrentStock;
                row.UnitCost = item.CostPrice;
                row.SupplierName = item.SupplierName;
                row.Status = "Active";
            }));
            added++;
        }

        return added;
    }

    private static async Task<int> BackfillPurchaseOrdersAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var existing = await db.PurchaseOrderItems.Select(i => i.PurchaseOrderId).Distinct().ToListAsync(ct);
        var orders = await db.PurchaseOrders.AsNoTracking().Where(o => o.ItemsJson != "[]").ToListAsync(ct);
        var added = 0;
        foreach (var order in orders)
        {
            if (existing.Contains(order.Key)) continue;
            foreach (var item in ReadArray(order.ItemsJson))
            {
                var name = Text(item, "itemName", "name", "description");
                if (string.IsNullOrWhiteSpace(name)) continue;
                db.PurchaseOrderItems.Add(New<PurchaseOrderItem>(row =>
                {
                    row.PurchaseOrderId = order.Key;
                    row.InventoryItemId = Text(item, "inventoryItemId", "itemId");
                    row.ItemName = Clip(name, 256);
                    row.Sku = Clip(Text(item, "sku"), 128);
                    row.QuantityOrdered = IntOrNull(item, "quantity", "quantityOrdered") ?? 0;
                    row.QuantityReceived = IntOrNull(item, "quantityReceived") ?? 0;
                    row.UnitCost = Dec(item, "unitCost", "cost");
                    row.TotalCost = Dec(item, "totalCost", "total");
                }));
                added++;
            }
        }

        return added;
    }

    private static T New<T>(Action<T> fill) where T : BaseEntity, new()
    {
        var row = new T();
        row.EnsureCreateDefaults();
        fill(row);
        return row;
    }

    private static List<JsonElement> ReadArray(string? json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
        {
            return new List<JsonElement>();
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                return new List<JsonElement>();
            }

            return document.RootElement.EnumerateArray().Select(element => element.Clone()).ToList();
        }
        catch (JsonException)
        {
            return new List<JsonElement>();
        }
    }

    private static string Text(JsonElement element, params string[] names)
    {
        if (element.ValueKind == JsonValueKind.String)
        {
            var acceptScalar = names.Any(name => name is "name" or "allergen" or "description" or "medicationName"
                or "drugName" or "procedureName" or "diagnosisName" or "itemName" or "surface" or "condition");
            return acceptScalar ? element.GetString() ?? string.Empty : string.Empty;
        }

        if (element.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        foreach (var name in names)
        {
            if (element.TryGetProperty(name, out var property) && property.ValueKind == JsonValueKind.String)
            {
                return property.GetString() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static string Clip(string? value, int max)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Length <= max ? value : value[..max];
    }

    private static int? IntOrNull(JsonElement element, params string[] names)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (var name in names)
        {
            if (!element.TryGetProperty(name, out var property))
            {
                continue;
            }

            if (property.ValueKind == JsonValueKind.Number && property.TryGetInt32(out var number))
            {
                return number;
            }

            if (property.ValueKind == JsonValueKind.String && int.TryParse(property.GetString(), out var parsed))
            {
                return parsed;
            }
        }

        return null;
    }

    private static decimal Dec(JsonElement element, params string[] names)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return 0;
        }

        foreach (var name in names)
        {
            if (!element.TryGetProperty(name, out var property))
            {
                continue;
            }

            if (property.ValueKind == JsonValueKind.Number && property.TryGetDecimal(out var number))
            {
                return number;
            }
        }

        return 0;
    }

    private static int? LeadingInt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var match = Regex.Match(value, @"-?\d+");
        return match.Success && int.TryParse(match.Value, out var number) ? number : null;
    }
}
