using Hangfire;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Hybrid;
using System.Threading.RateLimiting;

namespace ECommerce;

public static class DependencyInjection
{
    public static IServiceCollection AddDependences(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddOpenApi();

        services.Configure<StripeSettings>(configuration.GetSection("Stripe"));

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, Services.Services.ProductService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ICheckOutService, CheckOutService>();
        services.AddScoped<IRatingService ,  RatingService>();

        services.AddScoped<IProductRepo, ProductRepo>();
        services.AddScoped<ICategoryRepo, CategoryRepo>();
        services.AddScoped<IOrderRepo, OrderRepo>();
        services.AddScoped<ICartRepo, CartRepo>();
        services.AddScoped<IRoleRepo, RoleRepo>();
        services.AddScoped<IUserRepo, UserRepo>();
        services.AddScoped<IRatingRepo, RatingRepo>();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddFluentValidationAutoValidation();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        #region Caching

        services.AddStackExchangeRedisCache(options
            => options.Configuration = configuration.GetValue<string>("Redis:ConnectionString"));

        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromSeconds(30)
            };
        });

        #endregion

        #region Rate Limiter
        services.AddRateLimiter(options =>
        {
            options.AddPolicy("AuthStrict", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString(),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    })
            );

            options.AddPolicy("SignupLimiter", httpContext =>

                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString(),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 3,
                        Window = TimeSpan.FromMinutes(5),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    })
            );

            options.AddPolicy("EmailLimiter", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString(),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 2,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0,
                    })
            );

            options.AddConcurrencyLimiter("FixedLimiter", options =>
            {
                options.PermitLimit = 1000;
                options.QueueLimit = 100;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            });
        });
        #endregion

        #region Hangfire

        services.AddHangfire(config => config
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(configuration.GetConnectionString("Hangfire")));

        // Add the processing server as IHostedService
        services.AddHangfireServer();

        #endregion

        #region Auth Config
        services.AddScoped<IEmailSender, EmailService>();
        services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));

        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = true;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;
        });

        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<IJwtProvider, JwtProvider>();

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.sectionName)
            .ValidateDataAnnotations().ValidateOnStart();

        var jwtSettings = configuration.GetSection(JwtOptions.sectionName).Get<JwtOptions>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings!.Key)),
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                };
            });
        #endregion

        #region Database connection

        services.AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        var connection = configuration.GetConnectionString("default");
        services.AddDbContext<ApplicationDbContext>(
            options => options.UseSqlServer(connection)
            );
        #endregion

        #region Versioning
        services.AddApiVersioning(options =>
        {
            //options.ApiVersionReader = new UrlSegmentApiVersionReader();
            options.ReportApiVersions = true;
            options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1);
            options.AssumeDefaultVersionWhenUnspecified = true;

            options.ApiVersionReader = new HeaderApiVersionReader("x-api-version");
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });

        #endregion

        #region OpenApiServices
        services.AddEndpointsApiExplorer();

        var serviceProvider = services.BuildServiceProvider();
        var apiVersionDescriptionProvider = serviceProvider.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
        {
            services.AddOpenApi(description.GroupName, options =>
            {
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                //options.AddDocumentTransformer(new ApiVersioningTransformer());
            });
        }
        #endregion

        #region Add Mapster
        var mappingConfig = TypeAdapterConfig.GlobalSettings;
        mappingConfig.Scan(Assembly.GetExecutingAssembly());
        services.AddSingleton<IMapper>(new Mapper(mappingConfig));
        #endregion

        return services;
    }
}