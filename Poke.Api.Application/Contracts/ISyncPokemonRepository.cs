using Poke.Api.Domain.Data;

namespace Poke.Api.Application.Contracts;

public interface ISyncPokemonRepository
{
    Task<IDictionary<string, Stat>> GetAllStatsNamesAsync();
    Task<ICollection<int>> GetAllPokemonIdsAsync();
    Task AddPokemonAsync(Pokemon pokemon);
    Task AddStatAsync(Stat stat);
    Task AddPokemonStatAsync(PokemonStat stat);
    Task SaveChangesAsync();
}