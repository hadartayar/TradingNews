using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingNews.Api.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "News",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                    ProviderId = table.Column<string>(nullable: false),
                    Title = table.Column<string>(nullable: false),
                    Summary = table.Column<string>(nullable: false),
                    Url = table.Column<string>(nullable: false),
                    PublishedAt = table.Column<DateTime>(nullable: false),
                    Source = table.Column<string>(nullable: false),
                    ImageUrl = table.Column<string>(nullable: true),
                    InstrumentSymbols = table.Column<string>(nullable: false),
                    EnrichedSparklineBase64 = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table => { table.PrimaryKey("PK_News", x => x.Id); }
            );

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    IsConfirmed = table.Column<bool>(nullable: false)
                },
                constraints: table => { table.PrimaryKey("PK_Subscriptions", x => x.Id); }
            );

            migrationBuilder.CreateIndex(name: "IX_News_ProviderId", table: "News", column: "ProviderId", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Subscriptions_Email", table: "Subscriptions", column: "Email", unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "News");
            migrationBuilder.DropTable(name: "Subscriptions");
        }
    }
}
