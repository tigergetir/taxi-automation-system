using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverToTaxi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DriverId",
                table: "Taxis",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$W6rSc/1vaL1cMq64Ii56CO73wbv7tkYQHLKSgdUv7cH..HTz.1nwG");

            migrationBuilder.CreateIndex(
                name: "IX_Taxis_DriverId",
                table: "Taxis",
                column: "DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Taxis_Drivers_DriverId",
                table: "Taxis",
                column: "DriverId",
                principalTable: "Drivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Taxis_Drivers_DriverId",
                table: "Taxis");

            migrationBuilder.DropIndex(
                name: "IX_Taxis_DriverId",
                table: "Taxis");

            migrationBuilder.DropColumn(
                name: "DriverId",
                table: "Taxis");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$CW0vA/h0Tfk8PJHP5RXDMuZgw0oOJWZ.arB3i5C7Kre7po.IdirDG");
        }
    }
}
