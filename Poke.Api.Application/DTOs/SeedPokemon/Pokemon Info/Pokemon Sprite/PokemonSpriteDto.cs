using System.Text.Json.Serialization;

namespace Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info.Pokemon_Sprite;

public class PokemonSpriteDto
{
    [JsonPropertyName("front_default")] public string FrontSprite { get; set; } = null!;
    [JsonPropertyName("back_default")] public string BackSprite { get; set; } = null!;
    [JsonPropertyName("other")] public PokemonOtherSpritesDto OtherSpritesDto { get; set; } = null!;
}