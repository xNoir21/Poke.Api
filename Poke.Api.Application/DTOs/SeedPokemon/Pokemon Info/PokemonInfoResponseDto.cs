using System.Text.Json.Serialization;
using Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info.Pokemon_Sprite;

namespace Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info;

public class PokemonInfoResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    [JsonPropertyName("sprites")] public PokemonSpriteDto PokemonSpriteDto { get; set; } = null!;
    public int Height { get; set; }
    public int Weight { get; set; }

    [JsonPropertyName("stats")]
    public ICollection<PokemonInfoStatDto> InfoStatDtos { get; set; } = new List<PokemonInfoStatDto>();

    [JsonPropertyName("species")] public PokemonInfoSpeciesDto InfoSpeciesDto { get; set; } = null!;
}