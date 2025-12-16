using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace authenticationandauthorization.Migrations
{
    /// <inheritdoc />
    public partial class addedseeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "a18be9c0-aa65-4af8-bd17-00bd9344e575", null, "Admin", "ADMIN" },
                    { "a18bf10b-aa65-189f-bd17-00bd9344e575", null, "Customer", "CUSTOMER" },
                    { "a18bf10b-aa65-4af8-bd17-00bd9344e575", null, "Manager", "MANAGER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "ConcurrencyStamp", "Discriminator", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "Password", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "U53b01-aa65-189f-14pd-00bd9344e575", 0, "Default Address", "3fb206b3-00f6-454f-9d0d-0df61a88621c", "User", "manager@gmail.com", true, false, null, "MANAGER@GMAIL.COM", "MANAGER", "Manager@123", "AQAAAAIAAYagAAAAEM0RU0jbOCs0y9vYSCkRHR7B3dgJO1iR+Y5T/gjqOG5J8YiHXdIJBzTKGeMSiPVySA==", null, false, "", false, "Manager" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "a18bf10b-aa65-4af8-bd17-00bd9344e575", "U53b01-aa65-189f-14pd-00bd9344e575" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18bf10b-aa65-189f-bd17-00bd9344e575");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "a18bf10b-aa65-4af8-bd17-00bd9344e575", "U53b01-aa65-189f-14pd-00bd9344e575" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18bf10b-aa65-4af8-bd17-00bd9344e575");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "U53b01-aa65-189f-14pd-00bd9344e575");
        }
    }
}
