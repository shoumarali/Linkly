using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _2faProperites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Purpose",
                table: "UsersOtp",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8693994f-be86-4623-8fd0-05c8af2a8739", "AQAAAAIAAYagAAAAEH8zLFlszs0gJYlf3ohn9Alah3wn0SALGLcWWmdSKym+s6cxakP/imEnimvVFH1owg==", "d2ab5cc2-90ea-4f45-979c-04f62ee98a40" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Purpose",
                table: "UsersOtp");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c6ea2068-85c9-44eb-bd72-5bca2420fc02", "AQAAAAIAAYagAAAAEIYDrMEZnjVgmnw7mwUcgKHXwmTTf3VRK0saWyeUiRQPDAB//RJzSk8n9xcve9w8iw==", "e136c46b-aa9d-4ce4-8b53-ff3b593ec731" });
        }
    }
}
