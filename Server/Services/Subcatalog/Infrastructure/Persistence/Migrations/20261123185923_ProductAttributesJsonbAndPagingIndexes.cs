using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Subcatalog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ProductAttributesJsonbAndPagingIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_subcategories_CategoryId_Slug",
                table: "subcategories");

            migrationBuilder.DropIndex(
                name: "IX_products_SubcategoryId_Name",
                table: "products");

            migrationBuilder.AddColumn<string>(
                name: "attributes",
                table: "products",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.Sql(
                """
                UPDATE "products" AS p
                SET attributes = COALESCE(
                    (
                        SELECT jsonb_object_agg(lower(v."AttributeKey"), lower(v."Value"))
                        FROM "product_attribute_values" AS v
                        WHERE v."ProductId" = p."Id"
                    ),
                    '{}'::jsonb
                );
                """);

            migrationBuilder.DropTable(
                name: "product_attribute_values");

            migrationBuilder.CreateIndex(
                name: "IX_subcategories_CategoryId_Slug",
                table: "subcategories",
                columns: new[] { "CategoryId", "Slug" },
                unique: true,
                filter: "\"IsActive\" = TRUE");

            migrationBuilder.CreateIndex(
                name: "IX_products_attributes",
                table: "products",
                column: "attributes")
                .Annotation("Npgsql:IndexMethod", "gin");

            migrationBuilder.CreateIndex(
                name: "IX_products_SubcategoryId_Name_Id",
                table: "products",
                columns: new[] { "SubcategoryId", "Name", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "product_attribute_values",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttributeId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttributeKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_attribute_values", x => new { x.ProductId, x.AttributeId });
                    table.ForeignKey(
                        name: "FK_product_attribute_values_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_attribute_values_specification_attributes_Attribute~",
                        column: x => x.AttributeId,
                        principalTable: "specification_attributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                """
                INSERT INTO "product_attribute_values" ("ProductId", "AttributeId", "AttributeKey", "Value")
                SELECT p."Id", a."Id", item.key, item.value
                FROM "products" AS p
                CROSS JOIN LATERAL jsonb_each_text(p.attributes) AS item
                JOIN "specification_attributes" AS a
                  ON a."SubcategoryId" = p."SubcategoryId" AND a."Key" = item.key;
                """);

            migrationBuilder.DropIndex(
                name: "IX_subcategories_CategoryId_Slug",
                table: "subcategories");

            migrationBuilder.DropIndex(
                name: "IX_products_attributes",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_products_SubcategoryId_Name_Id",
                table: "products");

            migrationBuilder.DropColumn(
                name: "attributes",
                table: "products");

            migrationBuilder.CreateIndex(
                name: "IX_subcategories_CategoryId_Slug",
                table: "subcategories",
                columns: new[] { "CategoryId", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_products_SubcategoryId_Name",
                table: "products",
                columns: new[] { "SubcategoryId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_product_attribute_values_AttributeId",
                table: "product_attribute_values",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_product_attribute_values_AttributeKey_Value",
                table: "product_attribute_values",
                columns: new[] { "AttributeKey", "Value" });
        }
    }
}
