using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROJEKATgAspDotNet.Migrations;

/// <inheritdoc />
public partial class _20261208223724_AddProctoringNode : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProctoringNodes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NodeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Region = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProctoringNodes", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ProctoringNodes");
    }
}
