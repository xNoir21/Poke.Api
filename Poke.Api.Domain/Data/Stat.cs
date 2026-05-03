namespace Poke.Api.Domain.Data;

public class Stat
{
    public int Id { get; set; }
    public string Name { get; set; }

    public ICollection<PokemonStat> PokemonStats { get; set; } = new List<PokemonStat>();
}