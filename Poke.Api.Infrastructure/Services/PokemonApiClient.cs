using System.Net.Http.Json;
using Poke.Api.Application.Contracts;
using Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info;
using Poke.Api.Application.DTOs.SeedPokemon.Pokemon_List_Response;

namespace Poke.Api.Infrastructure.Services;

public class PokemonApiClient(IHttpClientFactory httpClientFactory) : IPokemonApiClient
{
    public async Task<PokemonListResponseDto?> GetPokemonListAsync(string uri)
    {
        var client = httpClientFactory.CreateClient();
        var listResponse =
            await client.GetFromJsonAsync<PokemonListResponseDto>(uri);
        return listResponse;
    }

    public Task<PokemonInfoResponseDto?> GetPokemonInfoAsync(string uri)
    {
        var client = httpClientFactory.CreateClient();
        return client.GetFromJsonAsync<PokemonInfoResponseDto>(uri);
    }
}