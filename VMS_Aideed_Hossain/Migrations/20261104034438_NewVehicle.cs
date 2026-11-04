using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VMS_Aideed_Hossain.Migrations
{
    /// <inheritdoc />
    public partial class NewVehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Vehicles",
                table: "Vehicles");

            migrationBuilder.RenameTable(
                name: "Vehicles",
                newName: "VehicleInfo");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "VehicleInfo",
                newName: "VehicleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VehicleInfo",
                table: "VehicleInfo",
                column: "VehicleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VehicleInfo",
                table: "VehicleInfo");

            migrationBuilder.RenameTable(
                name: "VehicleInfo",
                newName: "Vehicles");

            migrationBuilder.RenameColumn(
                name: "VehicleId",
                table: "Vehicles",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Vehicles",
                table: "Vehicles",
                column: "Id");
        }
    }
}
