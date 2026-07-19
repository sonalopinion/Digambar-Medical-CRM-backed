using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERPWEBAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPointsValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PointsValue",
                table: "StaffRewards",
                newName: "PointsVal");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$mHxBkZ9HPGgdJ2bL/zMboOqQNTWZcmWgv6dwlBVXKi1kOSQRhaX6e");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PointsVal",
                table: "StaffRewards",
                newName: "PointsValue");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$exct5MCV6CzA13DOUDF0buzIaZ0OSxGdCPPYoegAz74GzmWQMQ0dq");
        }
    }
}
