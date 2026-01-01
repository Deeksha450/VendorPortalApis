using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IdentityService.Migrations
{
    /// <inheritdoc />
    public partial class addfiledsmenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "userId",
                table: "UserInfo",
                newName: "empCode");

            migrationBuilder.RenameColumn(
                name: "moduleNmae",
                table: "Menus",
                newName: "moduleName");

            migrationBuilder.AddColumn<string>(
                name: "Roles",
                table: "UserInfo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<int>(
                name: "UserInfoId",
                table: "Menus",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Menus_UserInfoId",
                table: "Menus",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_UserInfo_UserInfoId",
                table: "Menus",
                column: "UserInfoId",
                principalTable: "UserInfo",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_UserInfo_UserInfoId",
                table: "Menus");

            migrationBuilder.DropIndex(
                name: "IX_Menus_UserInfoId",
                table: "Menus");

            migrationBuilder.DropColumn(
                name: "Roles",
                table: "UserInfo");

            migrationBuilder.DropColumn(
                name: "UserInfoId",
                table: "Menus");

            migrationBuilder.RenameColumn(
                name: "empCode",
                table: "UserInfo",
                newName: "userId");

            migrationBuilder.RenameColumn(
                name: "moduleName",
                table: "Menus",
                newName: "moduleNmae");
        }
    }
}
