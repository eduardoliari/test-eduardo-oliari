using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace Ambev.DeveloperEvaluation.ORM.Migrations;

[DbContext(typeof(DefaultContext))]
[Migration("20260812000000_AddSales")]
public class AddSales : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Sales",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SaleNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                SaleDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                CustomerId = table.Column<int>(type: "integer", nullable: false),
                CustomerName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                BranchId = table.Column<int>(type: "integer", nullable: false),
                BranchName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                TotalAmount = table.Column<decimal>(type: "numeric(28,2)", precision: 28, scale: 2, nullable: false),
                IsCancelled = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L)
            },
            constraints: table => table.PrimaryKey("PK_Sales", value => value.Id));

        migrationBuilder.CreateTable(
            name: "SaleItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SaleId = table.Column<int>(type: "integer", nullable: false),
                ProductId = table.Column<int>(type: "integer", nullable: false),
                ProductName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Quantity = table.Column<int>(type: "integer", nullable: false),
                UnitPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                DiscountPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                TotalAmount = table.Column<decimal>(type: "numeric(28,2)", precision: 28, scale: 2, nullable: false),
                IsCancelled = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SaleItems", value => value.Id);
                table.ForeignKey("FK_SaleItems_Sales_SaleId", value => value.SaleId, "Sales", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_Sales_SaleNumber", "Sales", "SaleNumber", unique: true);
        migrationBuilder.CreateIndex("IX_SaleItems_SaleId_ProductId", "SaleItems", new[] { "SaleId", "ProductId" }, unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("SaleItems");
        migrationBuilder.DropTable("Sales");
    }
}
