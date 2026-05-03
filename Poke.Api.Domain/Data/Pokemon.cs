namespace Poke.Api.Domain.Data;

public class Pokemon
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Height { get; set; }
    public int Weight { get; set; }
    public string SpriteURL { get; set; }
    public int SpeciesId { get; set; }

    public ICollection<PokemonStat> PokemonStats { get; set; } = new List<PokemonStat>();
}