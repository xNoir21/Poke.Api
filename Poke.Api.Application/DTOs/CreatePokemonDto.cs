using System.ComponentModel.DataAnnotations;

namespace Poke.Api.Application.DTOs;

public class CreatePokemonDto
{
    [Required] public int Id { get; set; }
    [Required] [MaxLength(50)] public string Name { get; set; } = null!;
    [Required] public int Height { get; set; }
    [Required] public int Weight { get; set; }
    [Required] [MaxLength(200)] public string SpriteUrl { get; set; } = null!;
    [Required] public int? BasePokemonId { get; set; }
}