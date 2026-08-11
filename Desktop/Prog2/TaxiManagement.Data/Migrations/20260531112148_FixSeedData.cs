using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxiManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$0nN2h09/4g8X8B9Z1hA.y.K5W21a0Q/h4387jX7Y2Z3b6a4a0H8Jm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$W6rSc/1vaL1cMq64Ii56CO73wbv7tkYQHLKSgdUv7cH..HTz.1nwG");
        }
    }
}
