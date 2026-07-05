using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetworkMonitor.Data.Migrations
{
    /// <inheritdoc />
    public partial class SyncDeviceSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastPingLatencyMs",
                table: "Devices",
                newName: "LatencyMs");

            migrationBuilder.DropColumn(
                name: "AdDescription",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "IconPath",
                table: "Devices");

            migrationBuilder.AddColumn<string>(
                name: "SmtpPassword",
                table: "AppSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmtpUsername",
                table: "AppSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ScanSubnets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SubnetCidr = table.Column<string>(type: "TEXT", nullable: false),
                    IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScanSubnets", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ScanSubnets",
                columns: new[] { "Id", "CreatedAtUtc", "IsEnabled", "SubnetCidr" },
                values: new object[] { 1, new DateTime(2026, 7, 2, 15, 34, 17, 0, DateTimeKind.Utc), true, "192.168.1.0/24" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScanSubnets");

            migrationBuilder.DropColumn(
                name: "SmtpPassword",
                table: "AppSettings");

            migrationBuilder.DropColumn(
                name: "SmtpUsername",
                table: "AppSettings");

            migrationBuilder.RenameColumn(
                name: "LatencyMs",
                table: "Devices",
                newName: "LastPingLatencyMs");

            migrationBuilder.AddColumn<string>(
                name: "AdDescription",
                table: "Devices",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IconPath",
                table: "Devices",
                type: "TEXT",
                nullable: true);
        }
    }
}
