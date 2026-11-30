using System.Text;
using FabricPlatform.API.Alerts.Application.Internal.QueryServices;
using FabricPlatform.API.Alerts.Application.QueryServices;
using FabricPlatform.API.Alerts.Domain.Repositories;
using FabricPlatform.API.Alerts.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using FabricPlatform.API.Batches.Application.CommandServices;
using FabricPlatform.API.Batches.Application.Internal.CommandServices;
using FabricPlatform.API.Batches.Application.Internal.QueryServices;
using FabricPlatform.API.Batches.Application.QueryServices;
using FabricPlatform.API.Batches.Domain.Repositories;
using FabricPlatform.API.Batches.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using FabricPlatform.API.IAM.Application.Internal.CommandServices;
using FabricPlatform.API.IAM.Application.Internal.OutboundServices;
using FabricPlatform.API.IAM.Application.Internal.QueryServices;
using FabricPlatform.API.IAM.Domain.Repositories;
using FabricPlatform.API.IAM.Domain.Services;
using FabricPlatform.API.IAM.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using FabricPlatform.API.Machinery.Application.CommandServices;
using FabricPlatform.API.Machinery.Application.Internal.CommandServices;
using FabricPlatform.API.Machinery.Application.Internal.QueryServices;
using FabricPlatform.API.Machinery.Application.QueryServices;
using FabricPlatform.API.Machinery.Domain.Repositories;
using FabricPlatform.API.Machinery.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using FabricPlatform.API.Machinery.Resources;
using FabricPlatform.API.Quality.Application.Internal.CommandHandlers;
using FabricPlatform.API.Quality.Application.Internal.QueryHandlers;
using FabricPlatform.API.Quality.Domain.Repositories;
using FabricPlatform.API.Quality.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using FabricPlatform.API.Reporting.Application.Internal.QueryServices;
using FabricPlatform.API.Reporting.Application.QueryServices;
using FabricPlatform.API.Shared.Domain.Repositories;
using FabricPlatform.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using FabricPlatform.API.Shared.Infrastructure.Interfaces.AspNetCore.OpenApi;
using FabricPlatform.API.Shared.Infrastructure.Mediator.Cortex.Configuration;
using FabricPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using FabricPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using FabricPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using FabricPlatform.API.Shared.Infrastructure.Pipeline.Middleware.Components;
using FabricPlatform.API.Shared.Resources;
using FabricPlatform.API.Shared.Resources.Errors;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Scalar.AspNetCore;
using ProblemDetailsFactory = FabricPlatform.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var corsOriginsEnv = Environment.GetEnvironmentVariable("CORS_ORIGINS");
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy", policy =>
    {
        if (!string.IsNullOrWhiteSpace(corsOriginsEnv))
        {
            var origins = corsOriginsEnv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            policy.WithOrigins(origins)
                .AllowAnyMethod()
                .AllowAnyHeader();
        }
        else
        {
            policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        }
    });
});

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    string connectionString;
    var dbHost = Environment.GetEnvironmentVariable("DB_HOST");

    if (!string.IsNullOrWhiteSpace(dbHost))
    {
        var dbPort = int.TryParse(Environment.GetEnvironmentVariable("DB_PORT"), out var port) ? port : 5432;
        var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? throw new InvalidOperationException("DB_NAME is not set.");
        var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? throw new InvalidOperationException("DB_USER is not set.");
        var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? throw new InvalidOperationException("DB_PASSWORD is not set.");
        var maxPool = int.TryParse(Environment.GetEnvironmentVariable("DB_MAX_POOL"), out var pool) ? pool : 2;

        var csBuilder = new NpgsqlConnectionStringBuilder
        {
            Host = dbHost,
            Port = dbPort,
            Database = dbName,
            Username = dbUser,
            Password = dbPassword,
            MaxPoolSize = maxPool,
            SslMode = SslMode.Require
        };
        connectionString = csBuilder.ConnectionString;
    }
    else
    {
        var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionStringTemplate))
            throw new InvalidOperationException("Database connection string is not set in the configuration.");

        connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    }

    options.UseNpgsql(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
                ?? builder.Configuration["TokenSettings:Secret"]
                ?? "FabricPlatform_SuperSecretKey_For_JWT_Authentication_2026_Min32Chars!";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddLocalization();
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<IStringLocalizer<MachineryMessage>, StringLocalizer<MachineryMessage>>();
builder.Services.AddSingleton<ProblemDetailsFactory>();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<IamBearerSecurityOperationTransformer>();
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<UserCommandService>();
builder.Services.AddScoped<UserQueryService>();

builder.Services.AddScoped<IMachineRepository, MachineRepository>();
builder.Services.AddScoped<IMachineCommandService, MachineCommandService>();
builder.Services.AddScoped<IMachineQueryService, MachineQueryService>();

builder.Services.AddScoped<IFabricInspectionRepository, FabricInspectionRepository>();
builder.Services.AddScoped<IDefectRepository, DefectRepository>();
builder.Services.AddScoped<CreateFabricInspectionCommandHandler>();
builder.Services.AddScoped<UpdateFabricInspectionParametersCommandHandler>();
builder.Services.AddScoped<UpdateFabricInspectionRollStatusCommandHandler>();
builder.Services.AddScoped<CreateDefectCommandHandler>();
builder.Services.AddScoped<UpdateDefectCommandHandler>();
builder.Services.AddScoped<GetAllFabricInspectionsQueryHandler>();
builder.Services.AddScoped<GetFabricInspectionByIdQueryHandler>();
builder.Services.AddScoped<GetAllDefectsQueryHandler>();

builder.Services.AddScoped<IBatchRepository, BatchRepository>();
builder.Services.AddScoped<IProductionOperatorRepository, ProductionOperatorRepository>();
builder.Services.AddScoped<ICreateBatchCommandService, BatchCommandService>();
builder.Services.AddScoped<IAssignOperatorToBatchCommandService, BatchCommandService>();
builder.Services.AddScoped<IUpdateBatchStageCommandService, BatchCommandService>();
builder.Services.AddScoped<IBatchOperationsCommandService, BatchCommandService>();
builder.Services.AddScoped<ICreateProductionOperatorCommandService, ProductionOperatorCommandService>();
builder.Services.AddScoped<IBatchQueryService, BatchQueryService>();
builder.Services.AddScoped<IBatchTraceabilityQueryService, BatchQueryService>();
builder.Services.AddScoped<IProductionOperatorQueryService, ProductionOperatorQueryService>();

builder.Services.AddScoped<IDashboardMetricsQueryService, DashboardMetricsQueryService>();

builder.Services.AddScoped<IAlertRepository, AlertRepository>();
builder.Services.AddScoped<IAlertQueryService, AlertQueryService>();

builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));

builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

app.UseExceptionHandler();

var supportedCultures = new[] { "en", "es" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", () => Results.Redirect("/scalar/v1")).AllowAnonymous();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" })).AllowAnonymous();

app.UseCors("AllowAllPolicy");

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();