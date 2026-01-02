using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class role : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IdentityRole<string>");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c7daae94-f3f8-4fe2-b8f7-fd1a0b007e23", null, "Admin", "ADMIN" },
                    { "ebb6bdb4-0280-4f76-87aa-7c88650efcdf", null, "User", "USER" }
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "20021a4b-a8a4-4110-a606-6b5d2f236cb2", "AQAAAAIAAYagAAAAEE3DtuQkqwPHr9XlEv8YAENDlF1SZWe8GmyJ5fhcleERnSb9xsopeJvMgEPrS2V4QQ==", "a4ef9a97-06e7-4458-92a4-d2b0ae3611bb" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ebb6bdb4-0280-4f76-87aa-7c88650efcdf", "c357568a-9387-4a69-b761-83c2b36f8f6e" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c7daae94-f3f8-4fe2-b8f7-fd1a0b007e23");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ebb6bdb4-0280-4f76-87aa-7c88650efcdf", "c357568a-9387-4a69-b761-83c2b36f8f6e" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ebb6bdb4-0280-4f76-87aa-7c88650efcdf");

            migrationBuilder.CreateTable(
                name: "IdentityRole<string>",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdentityRole<string>", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c357568a-9387-4a69-b761-83c2b36f8f6e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e1e0597c-bced-43f2-84d4-5bbb8af078fe", "AQAAAAIAAYagAAAAELBgcuZAeiRaHxExWupNwh2XUcK3XJNe3z86UguEsi5K59Sl9jTsrsKVuttyDLixeQ==", "b140bc8c-f92b-436c-b22e-5755a785a927" });

            migrationBuilder.InsertData(
                table: "IdentityRole<string>",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c7daae94-f3f8-4fe2-b8f7-fd1a0b007e23", null, "Admin", "ADMIN" },
                    { "ebb6bdb4-0280-4f76-87aa-7c88650efcdf", null, "User", "USER" }
                });
        }
    }
}
