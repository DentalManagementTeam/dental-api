using DMS.Application.Common.Interfaces;
using DMS.Application.Features.Dental;
using DMS.Infrastructure.Identity;
using DMS.Infrastructure.Persistence;
using DMS.Infrastructure.Persistence.Interceptors;
using DMS.Infrastructure.Persistence.Repositories;
using DMS.Infrastructure.Realtime;
using DMS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();

        // Security, Tokenization, Field Encryption & File Protection
        services.AddSingleton<IFieldEncryptionService, DMS.Infrastructure.Security.AesFieldEncryptionService>();
        services.AddSingleton<IJwtTokenService, DMS.Infrastructure.Security.JwtTokenService>();
        services.AddSingleton<ILoginThrottlingService, DMS.Infrastructure.Security.LoginThrottlingService>();
        services.AddSingleton<ISecureFileValidator, DMS.Infrastructure.Security.SecureFileValidator>();
        services.AddSingleton<IMalwareScanner, DMS.Infrastructure.Security.HeuristicAndEicarMalwareScanner>();
        services.AddScoped<ISecurityAuditService, DMS.Infrastructure.Security.SecurityAuditService>();

        services.AddScoped<AuditableEntitySaveChangesInterceptor>();

        var provider = configuration.GetValue<string>("Database:Provider") ?? "InMemory";
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                    sql.CommandTimeout(60);
                });
            }
            else
            {
                options.UseInMemoryDatabase("DentFlowDb");
            }

            if (configuration.GetValue("Database:EnableSensitiveDataLogging", false))
            {
                options.EnableSensitiveDataLogging();
            }

            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntitySaveChangesInterceptor>());
        });

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IDentalClinicService, DentalClinicService>();
        services.AddScoped<DMS.Application.Features.ChartAdmin.IChartAdminService, ChartAdminService>();
        services.AddScoped<DMS.Application.Features.Aftercare.IAftercareAdminService, AftercareAdminService>();
        services.AddScoped<DMS.Application.Features.DataGroups.IDataGroupAdminService, DataGroupAdminService>();
        services.AddScoped<DMS.Application.Features.ClinicMasters.IClinicMasterService, ClinicMasterService>();
        services.AddScoped<DMS.Application.Features.UserAccess.IUserAccessAdminService, UserAccessAdminService>();
        services.AddScoped<DMS.Application.Features.Departments.IDepartmentAdminService, DepartmentAdminService>();
        services.AddScoped<DMS.Application.Features.MacroAdmin.IMacroAdminService, MacroAdminService>();
        services.AddScoped<DMS.Application.Features.ScreenAdmin.IScreenAdminService, ScreenAdminService>();
        services.AddScoped<DMS.Application.Features.Edocs.IEdocsService, EdocsService>();
        services.AddScoped<IAppointmentBoardService, AppointmentBoardService>();
        services.AddScoped<ICheckInService, CheckInService>();
        services.AddScoped<IQueueService, QueueService>();
        services.AddScoped<IRealtimeNotifier, SignalRNotifier>();
        services.AddScoped<IErrorLogService, ErrorLogService>();
        services.AddScoped<ApplicationDbContextSeeder>();

        // Insurance Payer Integration Adapters
        services.AddSingleton<DMS.Infrastructure.Insurance.IInsurancePayerAdapter, DMS.Infrastructure.Insurance.Edi837DStandardAdapter>();
        services.AddSingleton<DMS.Infrastructure.Insurance.IInsurancePayerAdapter, DMS.Infrastructure.Insurance.RestApiPayerAdapter>();
        services.AddSingleton<DMS.Infrastructure.Insurance.IInsurancePayerAdapter, DMS.Infrastructure.Insurance.ClearinghousePortalAdapter>();
        services.AddSingleton<DMS.Infrastructure.Insurance.IInsurancePayerAdapter, DMS.Infrastructure.Insurance.PaperAdaFormAdapter>();
        services.AddSingleton<DMS.Infrastructure.Insurance.IInsurancePayerAdapterFactory, DMS.Infrastructure.Insurance.InsurancePayerAdapterFactory>();

        // Safe Memory Caching & Invalidation
        services.AddMemoryCache();
        services.AddSingleton<DMS.Infrastructure.Caching.ICacheService, DMS.Infrastructure.Caching.MemoryCacheService>();

        // Resilience Retry Policies
        services.AddSingleton<DMS.Infrastructure.Resilience.IResilientRetryPolicy, DMS.Infrastructure.Resilience.ResilientRetryPolicy>();

        // Operational Diagnostics & Performance Monitor
        services.AddSingleton<DMS.Infrastructure.Diagnostics.IPerformanceMonitor, DMS.Infrastructure.Diagnostics.PerformanceMonitor>();

        // Background Asynchronous Job Queue with Idempotency Deduplication
        services.AddSingleton<DMS.Infrastructure.BackgroundJobs.IBackgroundJobQueue, DMS.Infrastructure.BackgroundJobs.BackgroundJobQueue>();
        services.AddHostedService<DMS.Infrastructure.BackgroundJobs.BackgroundJobWorker>();

        // Centralized Notification & Communication Background Worker
        services.AddHostedService<DMS.Infrastructure.Notifications.NotificationBackgroundDispatcher>();

        return services;
    }
}
