using Microsoft.Extensions.DependencyInjection;
using Poke.Api.Application.Contracts;
using Poke.Api.Application.Services;

namespace Poke.Api.Application.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISyncPokemonService, SyncPokemonService>();
        return services;
    }
}