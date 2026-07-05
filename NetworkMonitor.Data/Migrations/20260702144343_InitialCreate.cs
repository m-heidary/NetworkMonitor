using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetworkMonitor.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ScanIntervalSeconds = table.Column<int>(type: "INTEGER", nullable: false),
                    SubnetRange = table.Column<string>(type: "TEXT", nullable: false),
                    EnableAdSync = table.Column<bool>(type: "INTEGER", nullable: false),
                    AdSyncIntervalMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                    EnableEmailAlerts = table.Column<bool>(type: "INTEGER", nullable: false),
                    SmtpHost = table.Column<string>(type: "TEXT", nullable: true),
                    SmtpPort = table.Column<int>(type: "INTEGER", nullable: false),
                    AlertRecipientEmail = table.Column<string>(type: "TEXT", nullable: true),
                    EnableTelegramAlerts = table.Column<bool>(type: "INTEGER", nullable: false),
                    TelegramBotToken = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramChatId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false),
                    MacAddress = table.Column<string>(type: "TEXT", maxLength: 17, nullable: false),
                    Hostname = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    MacVendor = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    OperatingSystem = table.Column<string>(type: "TEXT", nullable: true),
                    OsVersion = table.Column<string>(type: "TEXT", nullable: true),
                    LoggedInUser = table.Column<string>(type: "TEXT", nullable: true),
                    IsInActiveDirectory = table.Column<bool>(type: "INTEGER", nullable: false),
                    AdDistinguishedName = table.Column<string>(type: "TEXT", nullable: true),
                    AdOrganizationalUnit = table.Column<string>(type: "TEXT", nullable: true),
                    AdDescription = table.Column<string>(type: "TEXT", nullable: true),
                    AssignedUserName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    AssignedDepartment = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    IconPath = table.Column<string>(type: "TEXT", nullable: true),
                    FirstSeenUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastSeenUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastOfflineUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastPingLatencyMs = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeviceChangeLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    OldValue = table.Column<string>(type: "TEXT", nullable: true),
                    NewValue = table.Column<string>(type: "TEXT", nullable: true),
                    OccurredAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NotificationSent = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceChangeLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceChangeLogs_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceOpenPorts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    PortNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    ServiceName = table.Column<string>(type: "TEXT", nullable: true),
                    IsFlaggedInsecure = table.Column<bool>(type: "INTEGER", nullable: false),
                    DetectedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceOpenPorts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceOpenPorts_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AppSettings",
                columns: new[] { "Id", "AdSyncIntervalMinutes", "AlertRecipientEmail", "EnableAdSync", "EnableEmailAlerts", "EnableTelegramAlerts", "ScanIntervalSeconds", "SmtpHost", "SmtpPort", "SubnetRange", "TelegramBotToken", "TelegramChatId" },
                values: new object[] { 1, 60, null, true, false, false, 300, null, 587, "192.168.1.0/24", null, null });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceChangeLogs_DeviceId",
                table: "DeviceChangeLogs",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceChangeLogs_OccurredAtUtc",
                table: "DeviceChangeLogs",
                column: "OccurredAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceOpenPorts_DeviceId_PortNumber",
                table: "DeviceOpenPorts",
                columns: new[] { "DeviceId", "PortNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_Devices_IpAddress",
                table: "Devices",
                column: "IpAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devices_MacAddress",
                table: "Devices",
                column: "MacAddress");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");

            migrationBuilder.DropTable(
                name: "DeviceChangeLogs");

            migrationBuilder.DropTable(
                name: "DeviceOpenPorts");

            migrationBuilder.DropTable(
                name: "Devices");
        }
    }
}
