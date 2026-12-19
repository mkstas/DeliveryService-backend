using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OrderPartsAndDeliveryRoute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "latitude",
                table: "restaurant_addresses",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "longitude",
                table: "restaurant_addresses",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "delivery_latitude",
                table: "orders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "delivery_longitude",
                table: "orders",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "estimated_delivery_minutes",
                table: "orders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "route_summary_json",
                table: "orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "total_distance_km",
                table: "orders",
                type: "numeric",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "order_restaurant_parts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    restaurant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    restaurant_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_restaurant_parts", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_restaurant_parts_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_order_restaurant_parts_restaurant_addresses_restaurant_addr~",
                        column: x => x.restaurant_address_id,
                        principalTable: "restaurant_addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_order_restaurant_parts_restaurants_restaurant_id",
                        column: x => x.restaurant_id,
                        principalTable: "restaurants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_restaurant_part_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dish_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dish_name = table.Column<string>(type: "text", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_items_dishes_dish_id",
                        column: x => x.dish_id,
                        principalTable: "dishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_items_order_restaurant_parts_order_restaurant_part_id",
                        column: x => x.order_restaurant_part_id,
                        principalTable: "order_restaurant_parts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_items_dish_id",
                table: "order_items",
                column: "dish_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_restaurant_part_id",
                table: "order_items",
                column: "order_restaurant_part_id");

            migrationBuilder.Sql("""
                INSERT INTO order_restaurant_parts (id, order_id, restaurant_id, status, created_at, updated_at)
                SELECT gen_random_uuid(), o.id, d.restaurant_id, o.status, now(), now()
                FROM orders o
                CROSS JOIN LATERAL jsonb_array_elements(
                    CASE WHEN o.details IS NULL OR trim(o.details) = '' THEN '[]'::jsonb ELSE o.details::jsonb END
                ) AS detail
                JOIN dishes d ON d.id = (detail->>'dishId')::uuid
                GROUP BY o.id, d.restaurant_id, o.status;

                INSERT INTO order_items (id, order_restaurant_part_id, dish_id, dish_name, unit_price, quantity, created_at, updated_at)
                SELECT gen_random_uuid(), p.id, d.id, d.name, d.price, (detail->>'quantity')::int, now(), now()
                FROM orders o
                CROSS JOIN LATERAL jsonb_array_elements(
                    CASE WHEN o.details IS NULL OR trim(o.details) = '' THEN '[]'::jsonb ELSE o.details::jsonb END
                ) AS detail
                JOIN dishes d ON d.id = (detail->>'dishId')::uuid
                JOIN order_restaurant_parts p ON p.order_id = o.id AND p.restaurant_id = d.restaurant_id;

                UPDATE restaurant_addresses
                SET latitude = 58.602533, longitude = 49.666798
                WHERE latitude = 0 AND longitude = 0;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_order_restaurant_parts_order_id",
                table: "order_restaurant_parts",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_restaurant_parts_restaurant_address_id",
                table: "order_restaurant_parts",
                column: "restaurant_address_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_restaurant_parts_restaurant_id",
                table: "order_restaurant_parts",
                column: "restaurant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_items");

            migrationBuilder.DropTable(
                name: "order_restaurant_parts");

            migrationBuilder.DropColumn(
                name: "latitude",
                table: "restaurant_addresses");

            migrationBuilder.DropColumn(
                name: "longitude",
                table: "restaurant_addresses");

            migrationBuilder.DropColumn(
                name: "delivery_latitude",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "delivery_longitude",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "estimated_delivery_minutes",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "route_summary_json",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "total_distance_km",
                table: "orders");
        }
    }
}
