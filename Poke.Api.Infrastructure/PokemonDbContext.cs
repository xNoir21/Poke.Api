using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Poke.Api.Domain.Data;

namespace Poke.Api.Infrastructure;

public class PokemonDbContext(DbContextOptions<PokemonDbContext> options) : DbContext(options)
{
    public DbSet<Pokemon> Pokemons { get; set; }
    public DbSet<Stat> Stat { get; set; }
    public DbSet<PokemonStat> PokemonStat { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}