using System.Text.Json.Serialization;

namespace Poke.Api.DTOs.SeedPokemon.Pokemon_Info.Pokemon_Sprite;

public class PokemonOfficialArtworkDto
{
    [JsonPropertyName("front_default")] public string FrontOfficialArtwork { get; set; } = null!;
}