using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Poke.Api.Domain.Data;

namespace Poke.Api.Infrastructure.Configurations;

public class PokemonStatConfiguration : IEntityTypeConfiguration<PokemonStat>
{
    public void Configure(EntityTypeBuilder<PokemonStat> builder)
    {
        builder.HasKey(ps => new { ps.PokemonId, ps.StatId });
    }
}