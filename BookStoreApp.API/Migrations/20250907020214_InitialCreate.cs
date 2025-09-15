using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookStoreApp.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3ad27c89-2eeb-4c2f-a169-8a5e89d8760e", null, "User", "USER" },
                    { "cdbf11ea-001b-4492-8022-ea37cf86f369", null, "Administrator", "ADMINISTRATOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "7e1c2b3a-4d5e-6f7a-8b9c-0d1e2f3a4b5c", 0, "c0dacd3f-2dda-4312-be0a-33e3a9dfa844", "user@bookstore.com", false, "System", "User", false, null, "USER@BOOKSTORE.COM", "USER@BOOKSTORE.COM", "AQAAAAIAAYagAAAAEI4XE3yT9Iz2BuNnsbXK3C4WcsnS7MMCd9H3p1RZlWmGMvQ/agz/iK7QPVgJz2Vk/A==", null, false, "dcffcf78-b623-4ecc-b738-f96f978b85a1", false, "user@bookstore.com" },
                    { "de0b5c13-6f18-4647-9b4c-5da7b213d15c", 0, "d7735b16-c4c9-43c0-abde-5d0e9d0c3420", "admin@bookstore.com", false, "System", "Admin", false, null, "ADMIN@BOOKSTORE.COM", "ADMIN@BOOKSTORE.COM", "AQAAAAIAAYagAAAAEAxoeAHy6DQWpBUjWRzVi+++HAiHyJAVZtM+GW2dBD+Q5bvJI2R3FQaIgTV1csDscQ==", null, false, "4f31544f-e7dc-4bac-b8c3-5e3afa0016ae", false, "admin@bookstore.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "3ad27c89-2eeb-4c2f-a169-8a5e89d8760e", "7e1c2b3a-4d5e-6f7a-8b9c-0d1e2f3a4b5c" },
                    { "cdbf11ea-001b-4492-8022-ea37cf86f369", "de0b5c13-6f18-4647-9b4c-5da7b213d15c" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "3ad27c89-2eeb-4c2f-a169-8a5e89d8760e", "7e1c2b3a-4d5e-6f7a-8b9c-0d1e2f3a4b5c" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "cdbf11ea-001b-4492-8022-ea37cf86f369", "de0b5c13-6f18-4647-9b4c-5da7b213d15c" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3ad27c89-2eeb-4c2f-a169-8a5e89d8760e");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cdbf11ea-001b-4492-8022-ea37cf86f369");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7e1c2b3a-4d5e-6f7a-8b9c-0d1e2f3a4b5c");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "de0b5c13-6f18-4647-9b4c-5da7b213d15c");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");
        }
    }
}
