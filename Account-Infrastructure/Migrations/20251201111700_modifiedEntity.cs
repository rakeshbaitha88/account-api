using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Account_Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class modifiedEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "UserReferralCodes",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "UserReferralCodes");
        }
    }
}
