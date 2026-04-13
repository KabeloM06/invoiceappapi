using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InvoiceAppApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClientName = table.Column<string>(type: "TEXT", nullable: false),
                    ClientCompany = table.Column<string>(type: "TEXT", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false, defaultValue: "Pending"),
                    Total = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    InvoiceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Hours = table.Column<decimal>(type: "TEXT", nullable: false),
                    Rate = table.Column<decimal>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceItems_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "Id", "ClientCompany", "ClientName", "Date", "DueDate", "InvoiceNumber", "Status", "Total" },
                values: new object[,]
                {
                    { 1, "Smith & Associates", "John Smith", new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-001", "Sent", 2400m },
                    { 2, "Doe Legal Services", "Jane Doe", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-002", "Pending", 3600m },
                    { 3, "Johnson Corp", "Robert Johnson", new DateTime(2026, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-003", "Paid", 1800m },
                    { 4, "Garcia Consulting", "Maria Garcia", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-004", "Overdue", 2100m },
                    { 5, "Chen Industries", "Michael Chen", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "INV-005", "Sent", 4200m }
                });

            migrationBuilder.InsertData(
                table: "InvoiceItems",
                columns: new[] { "Id", "Amount", "Date", "Description", "Hours", "InvoiceId", "Rate" },
                values: new object[,]
                {
                    { 1, 1200m, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Legal consultation", 4m, 1, 300m },
                    { 2, 1200m, new DateTime(2026, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Contract review", 4m, 1, 300m },
                    { 3, 1050m, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Initial consultation", 3m, 2, 350m },
                    { 4, 1400m, new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Documentation preparation", 4m, 2, 350m },
                    { 5, 700m, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Client meeting", 2m, 2, 350m },
                    { 6, 1800m, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Legal research", 6m, 3, 300m },
                    { 7, 2100m, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Case analysis", 7m, 4, 300m },
                    { 8, 2000m, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate compliance", 5m, 5, 400m },
                    { 9, 2000m, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Legal advisory", 5m, 5, 400m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItems_InvoiceId",
                table: "InvoiceItems",
                column: "InvoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoiceItems");

            migrationBuilder.DropTable(
                name: "Invoices");
        }
    }
}
