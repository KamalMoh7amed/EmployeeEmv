using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Day2.Migrations
{
    /// <inheritdoc />
    public partial class AddGetEmployeeVm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateOn",
                table: "Employees",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteOn",
                table: "Employees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateOn",
                table: "Employees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "salary",
                table: "Employees",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateOn",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "DeleteOn",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "UpdateOn",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "salary",
                table: "Employees");
        }
    }
}
