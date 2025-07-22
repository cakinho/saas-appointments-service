using CoreService.Domain.Interfaces;
using CoreService.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CoreService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IHashService, BcryptHashService>();
        return services;
    }
}