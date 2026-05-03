using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Poke.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedPokemonTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pokemons_Pokemons_PokemonId",
                table: "Pokemons");

            migrationBuilder.DropIndex(
                name: "IX_Pokemons_PokemonId",
                table: "Pokemons");

            migrationBuilder.DropColumn(
                name: "PokemonId",
                table: "Pokemons");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PokemonId",
                table: "Pokemons",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pokemons_PokemonId",
                table: "Pokemons",
                column: "PokemonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pokemons_Pokemons_PokemonId",
                table: "Pokemons",
                column: "PokemonId",
                principalTable: "Pokemons",
                principalColumn: "Id");
        }
    }
}
