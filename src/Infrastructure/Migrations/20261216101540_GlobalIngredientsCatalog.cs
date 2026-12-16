using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GlobalIngredientsCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM dish_ingredients;");
            migrationBuilder.Sql("DELETE FROM ingredients;");

            migrationBuilder.DropForeignKey(
                name: "FK_ingredients_restaurants_restaurant_id",
                table: "ingredients");

            migrationBuilder.DropIndex(
                name: "IX_ingredients_restaurant_id",
                table: "ingredients");

            migrationBuilder.DropColumn(
                name: "restaurant_id",
                table: "ingredients");

            migrationBuilder.CreateIndex(
                name: "IX_ingredients_name",
                table: "ingredients",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ingredients_name",
                table: "ingredients");

            migrationBuilder.AddColumn<Guid>(
                name: "restaurant_id",
                table: "ingredients",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ingredients_restaurant_id",
                table: "ingredients",
                column: "restaurant_id");

            migrationBuilder.AddForeignKey(
                name: "FK_ingredients_restaurants_restaurant_id",
                table: "ingredients",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
