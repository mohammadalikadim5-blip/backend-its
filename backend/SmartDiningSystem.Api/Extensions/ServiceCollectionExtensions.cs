using FluentValidation;
using FluentValidation.AspNetCore;
using System.IO;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartDiningSystem.Application.Configuration;
using SmartDiningSystem.Infrastructure.Data;
using SmartDiningSystem.Infrastructure.Data.Seed;
using SmartDiningSystem.Application.Services.Interfaces;
using SmartDiningSystem.Application.Validation.Auth;
using SmartDiningSystem.Infrastructure.Services;

namespace SmartDiningSystem.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = PostgresConnectionStringResolver.ResolveRequiredConnectionString(configuration);

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<IraqOtpOptions>(configuration.GetSection(IraqOtpOptions.SectionName));
        services.Configure<AdminDevelopmentCredentialsOptions>(
            configuration.GetSection(AdminDevelopmentCredentialsOptions.SectionName));

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
        {
            jwtOptions.Issuer = "SmartDiningSystem";
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
        {
            jwtOptions.Audience = "SmartDiningSystem.Client";
        }

        // The committed appsettings ship a public placeholder secret. Signing JWTs with a
        // known key lets anyone forge Admin tokens, so outside Development we refuse to start
        // until a real secret is supplied (e.g. the Jwt__SecretKey environment variable on the
        // host). Development keeps working with a clearly-labelled local-only key.
        const string PlaceholderJwtSecret = "CHANGE_ME_WITH_A_LONG_RANDOM_SECRET";
        const string DevelopmentJwtSecret = "dev-only-insecure-jwt-signing-key-not-for-production-0123456789";

        var environmentName = configuration["ASPNETCORE_ENVIRONMENT"]
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";
        var isDevelopmentEnvironment = string.Equals(
            environmentName, "Development", StringComparison.OrdinalIgnoreCase);

        var jwtSecretIsUsable = !string.IsNullOrWhiteSpace(jwtOptions.SecretKey)
            && jwtOptions.SecretKey.Length >= 32
            && !string.Equals(jwtOptions.SecretKey, PlaceholderJwtSecret, StringComparison.Ordinal);

        if (!jwtSecretIsUsable)
        {
            if (isDevelopmentEnvironment)
            {
                jwtOptions.SecretKey = DevelopmentJwtSecret;
            }
            else
            {
                throw new InvalidOperationException(
                    "Jwt:SecretKey is missing, shorter than 32 characters, or still the public " +
                    "placeholder. Provide a strong secret via the Jwt__SecretKey environment " +
                    "variable before starting outside the Development environment.");
            }
        }

        // Keep the token-signing side (TokenService reads IOptions<JwtOptions>) in sync with the
        // resolved secret/issuer/audience used for validation above, so issued tokens validate.
        services.PostConfigure<JwtOptions>(options =>
        {
            options.Issuer = jwtOptions.Issuer;
            options.Audience = jwtOptions.Audience;
            options.SecretKey = jwtOptions.SecretKey;
        });

        var dataProtectionKeysPath = Path.Combine(AppContext.BaseDirectory, "DataProtectionKeys");
        Directory.CreateDirectory(dataProtectionKeysPath);

        services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
            .SetApplicationName("SmartDiningSystem.Api");

        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<RegisterUserRequestDtoValidator>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
                npgsqlOptions.MigrationsAssembly("SmartDiningSystem.Infrastructure")));

        services.AddAuthentication(options =>
            {
                options.DefaultScheme = AdminAuthenticationDefaults.PolicyScheme;
                options.DefaultAuthenticateScheme = AdminAuthenticationDefaults.PolicyScheme;
                options.DefaultChallengeScheme = AdminAuthenticationDefaults.PolicyScheme;
            })
            .AddPolicyScheme(AdminAuthenticationDefaults.PolicyScheme, "Smart Dining authentication", options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    if (context.Request.Path.StartsWithSegments("/mainadmin", StringComparison.OrdinalIgnoreCase))
                        return AdminAuthenticationDefaults.CookieScheme;
                    if (context.Request.Path.StartsWithSegments("/admin", StringComparison.OrdinalIgnoreCase))
                        return "AdminPortalAuth";
                    return JwtBearerDefaults.AuthenticationScheme;
                };
            })
            .AddCookie(AdminAuthenticationDefaults.CookieScheme, options =>
            {
                options.Cookie.Name = "SmartDining.Admin";
                options.LoginPath = "/mainadmin/login";
                options.AccessDeniedPath = "/mainadmin/login";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
            })
            .AddCookie("AdminPortalAuth", options =>
            {
                options.Cookie.Name = "SmartDining.AdminPortal";
                options.LoginPath = "/admin/login";
                options.AccessDeniedPath = "/admin/login";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    RoleClaimType = ClaimTypes.Role,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHashService, PasswordHashService>();
        services.AddScoped<IAdminAuthenticationService, AdminAuthenticationService>();
        services.AddScoped<IAdminAccountService, AdminAccountService>();
        services.AddScoped<IAdminDashboardService, AdminDashboardService>();
        services.AddScoped<IAdminRestaurantService, AdminRestaurantService>();
        services.AddScoped<IRestaurantQueryService, RestaurantQueryService>();
        services.AddScoped<IOwnerRestaurantProfileService, OwnerRestaurantProfileService>();
        services.AddScoped<IRestaurantRecommendationService, RestaurantRecommendationService>();
        services.AddScoped<IRestaurantRatingService, RestaurantRatingService>();
        services.AddScoped<IMenuRecommendationService, MenuRecommendationService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IMenuItemService, MenuItemService>();
        services.AddScoped<IRestaurantTableManagementService, RestaurantTableManagementService>();
        services.AddScoped<IRestaurantTableAccessService, RestaurantTableAccessService>();
        services.AddScoped<ITableAvailabilityService, TableAvailabilityService>();
        services.AddScoped<BookingService>();
        services.AddScoped<IBookingService>(serviceProvider => serviceProvider.GetRequiredService<BookingService>());
        services.AddScoped<ITableAccessFlowService, TableAccessFlowService>();
        services.AddScoped<IPublicTableMenuService, PublicTableMenuService>();
        services.AddScoped<ITableSessionOrderService, TableSessionOrderService>();
        services.AddScoped<IOwnerOrderWorkflowService, OwnerOrderWorkflowService>();
        services.AddScoped<IUserOrderTrackingService, UserOrderTrackingService>();
        services.AddScoped<ITeam10OrderTrackingService, Team10OrderTrackingService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddHttpClient<IOtpService, IraqOtpService>((serviceProvider, client) =>
        {
            var iraqOtpOptions = serviceProvider
                .GetRequiredService<Microsoft.Extensions.Options.IOptions<IraqOtpOptions>>()
                .Value;

            if (Uri.TryCreate(iraqOtpOptions.BaseUrl, UriKind.Absolute, out var baseUri))
            {
                client.BaseAddress = baseUri;
            }

            client.DefaultRequestHeaders.Accept.Clear();
            client.Timeout = TimeSpan.FromSeconds(15);
        });
        services.AddScoped<AdminSeedService>();

        return services;
    }
}
