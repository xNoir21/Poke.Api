using Microsoft.EntityFrameworkCore;
using Poke.Api.Application.Contracts;
using Poke.Api.Domain.Data;

namespace Poke.Api.Infrastructure.Repositories;

public class SyncPokemonRepository(PokemonDbContext context) : ISyncPokemonRepository
{
    public async Task<IDictionary<string, Stat>> GetAllStatsNamesAsync()
    {
        return await context.Stat.ToDictionaryAsync(s => s.Name);
    }

    public async Task<ICollection<int>> GetAllPokemonIdsAsync()
    {
        return await context.Pokemons.Select(p => p.Id).ToHashSetAsync();
    }

    public Task AddPokemonAsync(Pokemon pokemon)
    {
        context.Pokemons.Add(pokemon);
        return Task.CompletedTask;
    }

    public Task AddStatAsync(Stat stat)
    {
        context.Stat.Add(stat);
        return Task.CompletedTask;
    }

    public Task AddPokemonStatAsync(PokemonStat stat)
    {
        context.PokemonStat.Add(stat);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}