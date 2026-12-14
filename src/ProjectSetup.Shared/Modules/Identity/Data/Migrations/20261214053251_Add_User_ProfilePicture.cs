using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectSetup.Shared.Modules.Identity.Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_User_ProfilePicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProfilePicture",
                table: "identity_users",
                type: "character varying(260)",
                maxLength: 260,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "identity_users");
        }
    }
}
