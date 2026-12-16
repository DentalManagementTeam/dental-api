using System.Text;
using System.Text.Json.Serialization;
using DMS.Api.Authorization;
using DMS.Api.Extensions;
using DMS.Api.Middleware;
using DMS.Api.Services;
using DMS.Application;
using DMS.Application.Common.Interfaces;
using DMS.Application.Common.Models;
using DMS.Infrastructure;
using DMS.Infrastructure.Persistence;
using DMS.Infrastructure.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using DMS.Api.Monitoring;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

const string CorsPolicy = "DmsSpa";

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.WebHost.ConfigureKestrel(options =>
    {
        options.Limits.MinRequestBodyDataRate = null;
        options.Limits.MinResponseDataRate = null;
        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(2);
        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
    });

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .WriteTo.File(
            new CompactJsonFormatter(),
            path: "logs/dms-structured-.json",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 14));

    builder.Services.AddApplicationLayer();
    builder.Services.AddInfrastructureLayer(builder.Configuration);

    var jwtSecret = builder.Configuration["Jwt:Secret"];
    if (string.IsNullOrWhiteSpace(jwtSecret) || Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    {
        throw new InvalidOperationException("Jwt:Secret must be configured and at least 32 bytes.");
    }

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "DentFlowAPI",
                ValidAudience = builder.Configuration["Jwt:Audience"] ?? "DentFlowSpa",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ClockSkew = TimeSpan.FromMinutes(1),
                NameClaimType = System.Security.Claims.ClaimTypes.Name,
                RoleClaimType = System.Security.Claims.ClaimTypes.Role
            };
        });

    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
        AccessPolicies.Register(options);
    });

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

    builder.Services
        .AddControllers(options =>
        {
            options.SuppressAsyncSuffixInActionNames = false;
            options.Filters.Add<DMS.Api.Filters.RequestValidationFilter>();
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

    builder.Services.Configure<ApiBehaviorOptions>(options =>
    {
        options.SuppressModelStateInvalidFilter = false;
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .SelectMany(entry => entry.Value!.Errors.Select(error => new ApiError(entry.Key, error.ErrorMessage)))
                .ToList();

            return new BadRequestObjectResult(
                ApiResponse<object?>.Fail("The request could not be parsed.", errors, context.HttpContext.TraceIdentifier));
        };
    });

    builder.Services.AddSignalR(options =>
    {
        options.EnableDetailedErrors = builder.Environment.IsDevelopment();
    });

    builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

    builder.Services.AddDmsSwagger();
    builder.Services.AddHttpClient("external-health", client => client.Timeout = TimeSpan.FromSeconds(3));
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<ApplicationDbContext>("database", tags: ["ready"])
        .AddCheck<ExternalServiceHealthCheck>("external_services", tags: ["ready"]);

    var app = builder.Build();

    app.UseMiddleware<SecurityHeadersMiddleware>();
    app.UseMiddleware<RateLimitingMiddleware>();
    app.UseMiddleware<PerformanceLoggingMiddleware>();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0} ms";
        options.GetLevel = (httpContext, _, exception) =>
        {
            if (exception is not null || httpContext.Response.StatusCode >= 500) return LogEventLevel.Error;
            if (httpContext.Response.StatusCode >= 400) return LogEventLevel.Warning;
            return httpContext.Request.Path.StartsWithSegments("/api")
                ? LogEventLevel.Information
                : LogEventLevel.Debug;
        };
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("CorrelationId", httpContext.TraceIdentifier);
            diagnosticContext.Set("ClientIp", httpContext.Connection.RemoteIpAddress?.ToString());
            var userId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrWhiteSpace(userId)) diagnosticContext.Set("UserId", userId);
        };
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "DentFlow DMS API v1");
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            options.DisplayRequestDuration();
        });
    }
    else
    {
        app.UseHsts();
        app.UseHttpsRedirection();
    }

    app.UseCors(CorsPolicy);
    app.UseAuthentication();
    app.UseMiddleware<AuthenticatedIdentityMiddleware>();
    app.UseAuthorization();

    app.MapControllers();
    app.MapHub<NotificationHub>(NotificationHub.HubRoute);
    var healthJson = new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        ResponseWriter = HealthReportWriter.WriteAsync
    };
    app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = _ => false,
        ResponseWriter = HealthReportWriter.WriteAsync
    }).AllowAnonymous();
    app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = healthJson.ResponseWriter
    }).AllowAnonymous();

    // Ensure database exists and create tables if using a relational database like SQL Server
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (db.Database.IsRelational())
        {
            Log.Information("Ensuring SQL Server database and tables are created...");
            await db.Database.EnsureCreatedAsync();
        }

        var maintenanceLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseMaintenance");
        await DatabaseMaintenance.PrepareAsync(db, maintenanceLogger);

        try
        {
            await scope.ServiceProvider.GetRequiredService<DMS.Application.Features.UserAccess.IUserAccessAdminService>().EnsureCatalogAsync();
        }
        catch (Exception ex)
        {
            maintenanceLogger.LogWarning("User policy catalog sync failed: {ErrorType}", ex.GetType().Name);
        }

        if (builder.Configuration.GetValue("Database:SeedOnStartup", true))
        {
            var seeder = scope.ServiceProvider.GetRequiredService<ApplicationDbContextSeeder>();
            await seeder.SeedAsync();
        }

        await RelationalDetailBackfill.ApplyAsync(db, maintenanceLogger);
        await DatabaseMaintenance.AddForeignKeysAsync(db, maintenanceLogger);
    }

    Log.Information("DentFlow DMS API starting in {Environment}", app.Environment.EnvironmentName);

    await app.RunAsync();
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "DentFlow DMS API host terminated unexpectedly");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}
