using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Poke.Api.Data.Configurations;

public class PokemonStatConfiguration : IEntityTypeConfiguration<PokemonStat>
{
    public void Configure(EntityTypeBuilder<PokemonStat> builder)
    {
        builder.HasKey(ps => new { ps.PokemonId, ps.StatId });
    }
}