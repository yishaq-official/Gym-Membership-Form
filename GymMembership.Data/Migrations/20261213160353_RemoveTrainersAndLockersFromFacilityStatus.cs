using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMembership.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTrainersAndLockersFromFacilityStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OccupiedLockers",
                table: "FacilityStatuses");

            migrationBuilder.DropColumn(
                name: "TotalLockers",
                table: "FacilityStatuses");

            migrationBuilder.DropColumn(
                name: "TrainersOnDuty",
                table: "FacilityStatuses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OccupiedLockers",
                table: "FacilityStatuses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalLockers",
                table: "FacilityStatuses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TrainersOnDuty",
                table: "FacilityStatuses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
