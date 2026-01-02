using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class requestOtpTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OtpRequestTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResendCount = table.Column<int>(type: "int", nullable: false),
                    MaxResends = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtpRequestTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OtpRequestTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7eec915d-e635-4448-9c84-9d484cb0ac16", "AQAAAAIAAYagAAAAEA3UkZhN65c6kCNcG/3z8CcfKxetuRaOoLHvUIazB5E+JOLsnryzIQV9pYXpWW7aww==", "ce8ea440-6662-4dd1-bf1b-de246ca13f24" });

            migrationBuilder.CreateIndex(
                name: "IX_Links_ShortUrl",
                table: "Links",
                column: "ShortUrl",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OtpRequestTokens_ExpiresAtUtc",
                table: "OtpRequestTokens",
                column: "ExpiresAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_OtpRequestTokens_UserId",
                table: "OtpRequestTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OtpRequestTokens");

            migrationBuilder.DropIndex(
                name: "IX_Links_ShortUrl",
                table: "Links");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8693994f-be86-4623-8fd0-05c8af2a8739", "AQAAAAIAAYagAAAAEH8zLFlszs0gJYlf3ohn9Alah3wn0SALGLcWWmdSKym+s6cxakP/imEnimvVFH1owg==", "d2ab5cc2-90ea-4f45-979c-04f62ee98a40" });
        }
    }
}
