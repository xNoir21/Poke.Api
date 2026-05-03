using Microsoft.Extensions.DependencyInjection;
using Poke.Api.Application.Contracts;
using Poke.Api.Application.Services;
using Poke.Api.Infrastructure.Repositories;
using Poke.Api.Infrastructure.Services;

namespace Poke.Api.Infrastructure.DependencyInjection;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ISyncPokemonService, SyncPokemonService>();
        services.AddScoped<ISyncPokemonRepository, SyncPokemonRepository>();
        services.AddScoped<IPokemonApiClient, PokemonApiClient>();
        return services;
    }
}