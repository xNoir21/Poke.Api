namespace Poke.Api.Application.Contracts;

public interface ISyncPokemonService
{
    Task<bool> CreatePokemonAsync(int limit, int offset);
}