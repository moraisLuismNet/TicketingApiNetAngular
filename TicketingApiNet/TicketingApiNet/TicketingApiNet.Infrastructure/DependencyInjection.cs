using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketingApiNet.Infrastructure.Persistence.Common;
using MongoDB.Driver;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Infrastructure.Services;

namespace TicketingApiNet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var dbSettings = configuration.GetSection("DatabaseSettings");
        var databaseProvider = dbSettings["Provider"] ?? "SqlServer";
        var connectionString = dbSettings.GetSection("ConnectionStrings")[databaseProvider];

        if (string.IsNullOrEmpty(connectionString))
        {
            connectionString = configuration.GetConnectionString("Connection");
        }

        if (databaseProvider == "MongoDB")
        {
            var mongoUrl = new MongoUrl(connectionString);
            var databaseName = mongoUrl.DatabaseName ?? "TicketingDB";
            services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoUrl));
            services.AddScoped(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

            // Register Mongo Repositories
            services.AddScoped(typeof(TicketingApiNet.Domain.Interfaces.IRepository<>), typeof(TicketingApiNet.Infrastructure.Persistence.MongoDb.MongoRepository<>));
            services.AddScoped<TicketingApiNet.Domain.Interfaces.ITicketRepository, TicketingApiNet.Infrastructure.Persistence.MongoDb.MongoTicketRepository>();
        }
        else
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                switch (databaseProvider)
                {
                    case "Postgres":
                        options.UseNpgsql(connectionString);
                        break;
                    case "MySql":
                        var serverVersion = new MySqlServerVersion(new Version(8, 0, 0));
                        options.UseMySql(connectionString, serverVersion);
                        break;
                    case "Sqlite":
                        options.UseSqlite(connectionString);
                        break;
                    case "SqlServer":
                    default:
                        options.UseSqlServer(connectionString);
                        break;
                }
            });

            // Register EF Repositories
            services.AddScoped(typeof(TicketingApiNet.Domain.Interfaces.IRepository<>), typeof(TicketingApiNet.Infrastructure.Persistence.Common.EfRepository<>));
            services.AddScoped<TicketingApiNet.Domain.Interfaces.ITicketRepository, TicketingApiNet.Infrastructure.Persistence.Repositories.EfTicketRepository>();
            services.AddScoped<TicketingApiNet.Domain.Interfaces.IAuditLogRepository, TicketingApiNet.Infrastructure.Persistence.Repositories.EfAuditLogRepository>();
        }
        
        var storageProvider = configuration["StorageSettings:Provider"] ?? "Local";
        if (string.Equals(storageProvider, "Cloudinary", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<TicketingApiNet.Domain.Interfaces.IStorageService, TicketingApiNet.Infrastructure.Services.CloudinaryStorageService>();
        }
        else
        {
            services.AddScoped<TicketingApiNet.Domain.Interfaces.IStorageService, TicketingApiNet.Infrastructure.Services.LocalStorageService>();
        }

        services.AddScoped<TicketingApiNet.Domain.Interfaces.IEmailService, TicketingApiNet.Infrastructure.Services.BrevoEmailService>();

        services.AddSingleton<TicketingApiNet.Application.Interfaces.Authentication.IJwtTokenGenerator, TicketingApiNet.Infrastructure.Authentication.JwtTokenGenerator>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddAuthentication(defaultScheme: Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var secret = configuration["JwtSettings:Secret"];
                var issuer = configuration["JwtSettings:Issuer"];
                var audience = configuration["JwtSettings:Audience"];

                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secret!))
                };
            });

        return services;
    }
}
