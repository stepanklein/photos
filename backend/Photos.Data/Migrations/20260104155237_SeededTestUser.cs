using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Photos.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeededTestUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "PasswordHash", "Username" },
                values: new object[] { new Guid("5f4c5b46-de0f-4ce3-8ae2-3cf7c9a0480a"), "x", "TestUcet" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("5f4c5b46-de0f-4ce3-8ae2-3cf7c9a0480a"));
        }
    }
}
