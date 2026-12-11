using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Oid85.FinMarket.Momentum.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _10122026_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PortfolioSettingEntities",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    TickerListName = table.Column<string>(type: "text", nullable: false),
                    Tickers = table.Column<string>(type: "text", nullable: false),
                    StrategyParams = table.Column<string>(type: "text", nullable: false),
                    MoneySum = table.Column<double>(type: "double precision", nullable: false),
                    Leverage = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioSettingEntities", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PortfolioSettingEntities",
                schema: "public");
        }
    }
}
