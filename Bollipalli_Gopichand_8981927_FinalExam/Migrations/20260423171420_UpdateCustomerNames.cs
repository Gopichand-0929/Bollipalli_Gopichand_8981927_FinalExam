using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bollipalli_Gopichand_8981927_FinalExam.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Email", "FirstName", "LastName" },
                values: new object[] { "Gopichand.bollipalli@email.com", "Gopichand", "Bollipalli" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Email", "FirstName", "LastName" },
                values: new object[] { "your@email.com", "YourFirstName", "YourLastName" });
        }
    }
}
