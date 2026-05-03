using System.Text.Json.Serialization;

namespace Poke.Api.Application.DTOs.SeedPokemon.Pokemon_Info.Pokemon_Sprite;

public class PokemonOtherSpritesDto
{
    [JsonPropertyName("official-artwork")] public PokemonOfficialArtworkDto PokemonOfficialArtworkDto { get; set; }
}