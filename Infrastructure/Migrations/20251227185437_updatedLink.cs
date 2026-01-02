using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatedLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Links",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e436d972-0a9c-48c9-a070-f8347392986e", "AQAAAAIAAYagAAAAEEQHomsy/U4lhzPeeK1EZOXa6lnaEwdHoei0Dga9LzLp/Fm431052/+6HlqHlOIaKA==", "5a8fe033-1727-4db1-aed4-ec65b18f592c" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "CreatedAt",
                table: "Links",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5948aa95-313c-4072-96fd-15e42b31c781", "AQAAAAIAAYagAAAAEHFJWZJiRqb/8YKHuXs+cpIOA7dTfcalKuOiNrawhAwevmCz/4BKs0QdFIRN8TJtvQ==", "202f56e8-df70-4c82-9c04-3236ced2097b" });
        }
    }
}
