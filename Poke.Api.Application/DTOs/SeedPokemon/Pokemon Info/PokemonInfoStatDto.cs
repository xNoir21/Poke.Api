using System.Text.Json.Serialization;

namespace Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info;

public class PokemonInfoStatDto
{
    [JsonPropertyName("base_stat")] public int BaseStat { get; set; }
    [JsonPropertyName("stat")] public PokemonStatListDto PokemonStatListDto { get; set; } = null!;
}