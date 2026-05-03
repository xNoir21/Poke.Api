using Microsoft.AspNetCore.Mvc;
using Poke.Api.Application.Contracts;

namespace Poke.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SyncPokemonController(ISyncPokemonService pokemonService) : ControllerBase
{
    [HttpPost("seed")]
    public async Task<ActionResult> SeedPokemon([FromQuery] int limit = 20, [FromQuery] int offset = 0)
    {
        var result = await pokemonService.CreatePokemonAsync(limit, offset);
        if (!result) return BadRequest();
        return Ok();
    }
}