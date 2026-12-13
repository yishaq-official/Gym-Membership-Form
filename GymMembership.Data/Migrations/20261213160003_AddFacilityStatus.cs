using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMembership.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFacilityStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FacilityStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TodayVisits = table.Column<int>(type: "int", nullable: false),
                    PeakHours = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "5:00 PM - 8:00 PM"),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    CurrentVisitors = table.Column<int>(type: "int", nullable: false),
                    TrainersOnDuty = table.Column<int>(type: "int", nullable: false),
                    TotalLockers = table.Column<int>(type: "int", nullable: false),
                    OccupiedLockers = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacilityStatuses", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FacilityStatuses");
        }
    }
}
