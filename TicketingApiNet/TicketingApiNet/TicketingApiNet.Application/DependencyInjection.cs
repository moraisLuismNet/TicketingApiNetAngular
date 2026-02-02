using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace TicketingApiNet.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        
        services.AddScoped<Interfaces.ITicketService, Services.TicketService>();
        services.AddScoped<Interfaces.IUserService, Services.UserService>();
        services.AddScoped<Interfaces.IAuthService, Services.AuthService>();
        services.AddScoped<Interfaces.IAuditLogService, Services.AuditLogService>();

        return services;
    }
}
