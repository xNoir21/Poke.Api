using System.Text.Json.Serialization;

namespace Poke.Api.Application.DTOs.SeedPokemon.Pokemon_List_Response;

public class PokemonListResponseDto
{
    [JsonPropertyName("results")]
    public ICollection<PokemonListItemResponseDto> ItemResponseDtos { get; set; } =
        new List<PokemonListItemResponseDto>();
}