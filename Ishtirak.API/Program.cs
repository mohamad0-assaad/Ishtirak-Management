
using Ishtirak.Application.Configurations;
using Ishtirak.Application.Services.SubscriptionServices;
using Ishtirak.Application.Services.UserServices;
using Ishtirak.Domains.Entities;
using Ishtirak.Application.Services.GeneratorServices;
using Scalar.AspNetCore;
using Ishtirak.Application.Services.CustomerServices;
using Ishtirak.Application.Services.SubscriptionPlanServices;
using Ishtirak.Domains.Repositories;
using Ishtirak.MSSQL.Data;
using Ishtirak.MSSQL.Data.Repositories;
using Ishtirak.Application.Services.PaymentServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using NSwag;
using NSwag.Generation.Processors.Security;
using Ishtirak.Application.Services.InvoiceServices;

var builder = WebApplication.CreateBuilder(args);

// 1. API services
builder.Services.AddControllers();
builder.Services.AddOpenApiDocument(options =>
{
    options.DocumentName = "v1";
    options.Title = "Ishtirak API";
    options.AddSecurity("Bearer", new OpenApiSecurityScheme
    {
        Type = OpenApiSecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste your JWT token here (without the Bearer prefix)."
    });
    options.OperationProcessors.Add(
        new AspNetCoreOperationSecurityScopeProcessor("Bearer"));
});

// 2. Database
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// 3. JWT configuration
var jwtSettings = builder.Configuration
    .GetSection("JWTConfigurations")
    .Get<JWTConfigurations>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.TokenSecret) ||
    Encoding.UTF8.GetByteCount(jwtSettings.TokenSecret) < 32)
{
    throw new InvalidOperationException(
        "Configure a JWT secret of at least 32 bytes.");
}

if (string.IsNullOrWhiteSpace(jwtSettings.TokenIssuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.TokenAudience) ||
    jwtSettings.DurationInDays <= 0)
{
    throw new InvalidOperationException(
        "JWT issuer, audience or duration is invalid.");
}

builder.Services.AddSingleton(jwtSettings);

// 4. JWT authentication
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings.TokenIssuer,
                ValidAudience = jwtSettings.TokenAudience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        jwtSettings.TokenSecret)),

                RoleClaimType =
                    System.Security.Claims.ClaimTypes.Role,

                ClockSkew = TimeSpan.Zero
            };
    });

// 5. Authorization
builder.Services.AddAuthorization();

// 6. Dependency injection
builder.Services.AddScoped<
    IRepository<User>, Repository<User>>();


builder.Services.AddScoped<
    IRepository<Role>, Repository<Role>>();


builder.Services.AddScoped<
    IRepository<Generator>, Repository<Generator>>();

builder.Services.AddScoped<
    IGeneratorService, GeneratorService>();


builder.Services.AddScoped<
    IRepository<Payment>,
    Repository<Payment>>();

builder.Services.AddScoped<
    IPaymentService,
    PaymentService>();


builder.Services.AddScoped<
    IRepository<Invoice>,
    Repository<Invoice>>();

builder.Services.AddScoped<
    IInvoiceService,
    InvoiceService>();


builder.Services.AddScoped<
    IRepository<Customer>, Repository<Customer>>();

builder.Services.AddScoped<
    IRepository<Subscription>,
    Repository<Subscription>>();

builder.Services.AddScoped<
    ISubscriptionService,
    SubscriptionService>();


builder.Services.AddScoped<
    ICustomerService, CustomerService>();


builder.Services.AddScoped<
    IRepository<SubscriptionPlan>,
    Repository<SubscriptionPlan>>();

builder.Services.AddScoped<
    ISubscriptionPlanService,
    SubscriptionPlanService>();



builder.Services.AddScoped<
    IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddScoped<
    IUserService, UserService>();

builder.Services.AddScoped<
    ITokenGenerator, JwtTokenGenerator>();

var app = builder.Build();

// 7. OpenAPI
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi(options =>
    {
        options.Path = "/openapi/{documentName}.json";
    });
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("My API");
        options.WithTheme(ScalarTheme.Default);
        options.WithSidebar(true);
    });
    app.UseSwaggerUi(options =>
    {
        options.Path = "/swagger";
        options.DocumentPath = "/openapi/{documentName}.json";
    });
}



if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<MyDbContext>();

    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<User>>();

    var adminEmail = builder.Configuration[
        "BootstrapAdmin:Email"]?.Trim().ToLowerInvariant();

    var adminPassword = builder.Configuration[
        "BootstrapAdmin:Password"];

    var adminName = builder.Configuration[
        "BootstrapAdmin:Name"] ?? "Ishtirak Admin";

    if (!string.IsNullOrWhiteSpace(adminEmail) &&
        !string.IsNullOrWhiteSpace(adminPassword))
    {
        var adminRole = await db.Roles
            .FirstOrDefaultAsync(r =>
                r.Name == "Admin" && !r.IsDeleted);

        if (adminRole == null)
            throw new InvalidOperationException(
                "Create the Admin role first.");

        var existingAdmin = await db.Users
            .AnyAsync(u => u.Email == adminEmail);

        if (!existingAdmin)
        {
            var admin = new User
            {
                Name = adminName,
                Email = adminEmail
            };

            admin.Password = hasher.HashPassword(
                admin, adminPassword);

            admin.UserRoles.Add(new UserRole
            {
                RoleId = adminRole.ID
            });

            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }
    }
}

// 8. HTTP middleware
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
