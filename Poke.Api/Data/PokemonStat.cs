namespace Poke.Api.Data;

public class PokemonStat
{
    public int PokemonId { get; set; }
    public Pokemon Pokemon { get; set; }

    public int StatId { get; set; }
    public Stat Stat { get; set; }

    public int BaseValue { get; set; }
}