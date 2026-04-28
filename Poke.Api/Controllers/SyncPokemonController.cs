using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Poke.Api.Data;
using Poke.Api.DTOs.SeedPokemon.Pokemon_Info;
using Poke.Api.DTOs.SeedPokemon.Pokemon_List_Response;

namespace Poke.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SyncPokemonController(PokemonDbContext context, IHttpClientFactory httpClientFactory) : ControllerBase
{
    [HttpPost("seed")]
    public async Task<ActionResult> SeedPokemon([FromQuery] int limit =20, [FromQuery] int offset = 0)
    {
        var client = httpClientFactory.CreateClient();
        var listResponse =
            await client.GetFromJsonAsync<PokemonListResponseDto>(
                $"https://pokeapi.co/api/v2/pokemon?limit={limit}&offset={offset}");

        if (listResponse?.ItemResponseDtos == null)
            return BadRequest("Failed to fetch Pokémon list");
        
        var existingStats = await context.Stat.ToDictionaryAsync(s => s.Name);
        var existingPokemonsIds = await context.Pokemons.Select(p => p.Id).ToHashSetAsync();

        foreach (var pkmn in listResponse.ItemResponseDtos)
        {
            var pokemon = await client.GetFromJsonAsync<PokemonInfoResponseDto>(pkmn.Url);

            if (pokemon == null) continue;

            if (existingPokemonsIds.Contains(pokemon.Id)) continue;

            var speciesId = int.Parse(pokemon.InfoSpeciesDto.Url.TrimEnd('/').Split('/').Last());

            var pkmnSpriteUrl = pokemon.PokemonSpriteDto.OtherSpritesDto.PokemonOfficialArtworkDto.FrontOfficialArtwork ??
                                pokemon.PokemonSpriteDto.FrontSprite;
            
            var newPokemon = new Pokemon
            {
                Id = pokemon.Id,
                Name = pokemon.Name,
                Height = pokemon.Height,
                Weight = pokemon.Weight,
                SpriteURL = pkmnSpriteUrl,
                SpeciesId = speciesId
            };

            context.Pokemons.Add(newPokemon);

            foreach (var stat in pokemon.InfoStatDtos)
            {
                if (!existingStats.TryGetValue(stat.PokemonStatListDto.Name, out var statEntity))
                {
                    statEntity = new Stat
                    {
                        Name = stat.PokemonStatListDto.Name
                    };
                    context.Stat.Add(statEntity);
                    existingStats.Add(stat.PokemonStatListDto.Name, statEntity);
                }

                var statItem = new PokemonStat
                {
                    BaseValue = stat.BaseStat,
                    Pokemon = newPokemon,
                    Stat = statEntity
                };
                context.PokemonStat.Add(statItem);
            }
        }

        await context.SaveChangesAsync();
        return Ok();
    }
}