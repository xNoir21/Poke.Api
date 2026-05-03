using Poke.Api.Application.Contracts;
using Poke.Api.Domain.Data;

namespace Poke.Api.Application.Services;

public class SyncPokemonService(ISyncPokemonRepository pokemonRepository, IPokemonApiClient pokemonApiClient)
    : ISyncPokemonService
{
    public async Task<bool> CreatePokemonAsync(int limit, int offset)
    {
        var listResponse =
            await pokemonApiClient.GetPokemonListAsync(
                $"https://pokeapi.co/api/v2/pokemon?limit={limit}&offset={offset}");

        if (listResponse?.ItemResponseDtos == null)
            return false; //BadRequest("Failed to fetch Pokémon list");

        var existingStats = await pokemonRepository.GetAllStatsNamesAsync();
        var existingPokemonsIds = await pokemonRepository.GetAllPokemonIdsAsync();

        foreach (var pkmn in listResponse.ItemResponseDtos)
        {
            var pokemon = await pokemonApiClient.GetPokemonInfoAsync(pkmn.Url);

            if (pokemon == null) continue;

            if (existingPokemonsIds.Contains(pokemon.Id)) continue;

            var speciesId = int.Parse(pokemon.InfoSpeciesDto.Url.TrimEnd('/').Split('/').Last());

            var pkmnSpriteUrl =
                pokemon.PokemonSpriteDto.OtherSpritesDto.PokemonOfficialArtworkDto.FrontOfficialArtwork ??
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

            await pokemonRepository.AddPokemonAsync(newPokemon);

            foreach (var stat in pokemon.InfoStatDtos)
            {
                if (!existingStats.TryGetValue(stat.PokemonStatListDto.Name, out var statEntity))
                {
                    statEntity = new Stat
                    {
                        Name = stat.PokemonStatListDto.Name
                    };
                    await pokemonRepository.AddStatAsync(statEntity);
                    existingStats.Add(stat.PokemonStatListDto.Name, statEntity);
                }

                var statItem = new PokemonStat
                {
                    BaseValue = stat.BaseStat,
                    Pokemon = newPokemon,
                    Stat = statEntity
                };
                await pokemonRepository.AddPokemonStatAsync(statItem);
            }
        }

        await pokemonRepository.SaveChangesAsync();
        return true;
        //return; Ok();
    }
}