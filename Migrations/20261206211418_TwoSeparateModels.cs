using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PROJEKATgAspDotNet.Migrations;

/// <inheritdoc />
public partial class _20261206211418_TwoSeparateModels : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ContactRequests",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ExamSubject = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                InquiryTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Message = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ContactRequests", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "InquiryTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InquiryTypes", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "InquiryTypes",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Remote Exam Setup" },
                { 2, "Prompt Injection & AI Security" },
                { 3, "Other Proctoring Products" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ContactRequests");

        migrationBuilder.DropTable(
            name: "InquiryTypes");
    }
}
