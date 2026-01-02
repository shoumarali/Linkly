using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddingRevokedAddForRefreshToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RevokedAt",
                table: "RefreshTokens",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e4297a73-2e11-45b8-a4f6-bc67c6d4c85e", "AQAAAAIAAYagAAAAEJRtMfCARshDXCJiLlXTp4e8WTskShd9PgKq0Yb0RJ4LKexPhQPI6DzlA1Pn8l3unQ==", "7a5b2b28-25e8-4989-b282-21a803058cf4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RevokedAt",
                table: "RefreshTokens");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "24b1fe79-7884-459c-9e27-190153b2b9ee", "AQAAAAIAAYagAAAAEG+OG1DS6z0nQrArBP8dGm9QlhO/Z0cbbBILzwWQAhGp3auSHFOVm72Ca8NEvZhSrg==", "c39ffea0-c145-4d99-ae73-0f01a7677faa" });
        }
    }
}
