using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class userOtp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UsersOtp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OtpHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersOtp", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersOtp_AspNetUsers_UserId",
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
                values: new object[] { "c6ea2068-85c9-44eb-bd72-5bca2420fc02", "AQAAAAIAAYagAAAAEIYDrMEZnjVgmnw7mwUcgKHXwmTTf3VRK0saWyeUiRQPDAB//RJzSk8n9xcve9w8iw==", "e136c46b-aa9d-4ce4-8b53-ff3b593ec731" });

            migrationBuilder.CreateIndex(
                name: "IX_UsersOtp_UserId_IsUsed_ExpiresAtUtc",
                table: "UsersOtp",
                columns: new[] { "UserId", "IsUsed", "ExpiresAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UsersOtp");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "78801ee7-6524-4755-a43f-0d7d2c0eb5dd", "AQAAAAIAAYagAAAAEFLYfdfqYusVqWwW8eJdk0Mq3FD2EX8O8dPxZvQupVsahQ61NF4SR+XCze3MPO5hOw==", "a2273a99-11bd-4467-abee-97d7d695c63c" });
        }
    }
}
