using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EP.ApplicationService.Infrastructure.Projections.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationSummaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationSummaries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicantName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApplicationType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationSummaries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationSummaries_ApplicantName",
                table: "ApplicationSummaries",
                column: "ApplicantName");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationSummaries_Status",
                table: "ApplicationSummaries",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationSummaries");
        }
    }
}
