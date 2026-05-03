using Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info;
using Poke.Api.Application.DTOs.SeedPokemon.Pokemon_List_Response;

namespace Poke.Api.Application.Contracts;

public interface IPokemonApiClient
{
    Task<PokemonListResponseDto?> GetPokemonListAsync(string uri);
    Task<PokemonInfoResponseDto?> GetPokemonInfoAsync(string uri);
}