using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class requestOtpTableToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "OtpRequestTokens",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5948aa95-313c-4072-96fd-15e42b31c781", "AQAAAAIAAYagAAAAEHFJWZJiRqb/8YKHuXs+cpIOA7dTfcalKuOiNrawhAwevmCz/4BKs0QdFIRN8TJtvQ==", "202f56e8-df70-4c82-9c04-3236ced2097b" });

            migrationBuilder.CreateIndex(
                name: "IX_OtpRequestTokens_Token",
                table: "OtpRequestTokens",
                column: "Token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OtpRequestTokens_Token",
                table: "OtpRequestTokens");

            migrationBuilder.DropColumn(
                name: "Token",
                table: "OtpRequestTokens");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7eec915d-e635-4448-9c84-9d484cb0ac16", "AQAAAAIAAYagAAAAEA3UkZhN65c6kCNcG/3z8CcfKxetuRaOoLHvUIazB5E+JOLsnryzIQV9pYXpWW7aww==", "ce8ea440-6662-4dd1-bf1b-de246ca13f24" });
        }
    }
}
