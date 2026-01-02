using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddingRevokedAddForRefreshToken1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RevokedAt",
                table: "RefreshTokens",
                newName: "RevokedAtUtc");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "78801ee7-6524-4755-a43f-0d7d2c0eb5dd", "AQAAAAIAAYagAAAAEFLYfdfqYusVqWwW8eJdk0Mq3FD2EX8O8dPxZvQupVsahQ61NF4SR+XCze3MPO5hOw==", "a2273a99-11bd-4467-abee-97d7d695c63c" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RevokedAtUtc",
                table: "RefreshTokens",
                newName: "RevokedAt");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e4297a73-2e11-45b8-a4f6-bc67c6d4c85e", "AQAAAAIAAYagAAAAEJRtMfCARshDXCJiLlXTp4e8WTskShd9PgKq0Yb0RJ4LKexPhQPI6DzlA1Pn8l3unQ==", "7a5b2b28-25e8-4989-b282-21a803058cf4" });
        }
    }
}
