using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SREStudio.Migrations
{
    /// <inheritdoc />
    public partial class sqlite_migration_641 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rule",
                columns: table => new
                {
                    WorkflowGeneratorRuleId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GenevaMonitoringAccount = table.Column<string>(type: "TEXT", nullable: true),
                    MonitorOwningTeam = table.Column<string>(type: "TEXT", nullable: true),
                    MonitorId = table.Column<string>(type: "TEXT", nullable: true),
                    EnrichmentKustoFunction = table.Column<string>(type: "TEXT", nullable: true),
                    AutoRouteKustoFunction = table.Column<string>(type: "TEXT", nullable: true),
                    OwnerAlias = table.Column<string>(type: "TEXT", nullable: true),
                    Cplatautoroutingenabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    ShieldEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AutoTriage = table.Column<bool>(type: "INTEGER", nullable: false),
                    AIinsightsEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    isActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    IngestionTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rule", x => x.WorkflowGeneratorRuleId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rule");
        }
    }
}
