using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhotoGalleryApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPackagesAndIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Packages_CurrentPackageId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Packages_PendingPackageId",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Packages_CurrentPackageId",
                table: "AspNetUsers",
                column: "CurrentPackageId",
                principalTable: "Packages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Packages_PendingPackageId",
                table: "AspNetUsers",
                column: "PendingPackageId",
                principalTable: "Packages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Packages_CurrentPackageId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Packages_PendingPackageId",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Packages_CurrentPackageId",
                table: "AspNetUsers",
                column: "CurrentPackageId",
                principalTable: "Packages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Packages_PendingPackageId",
                table: "AspNetUsers",
                column: "PendingPackageId",
                principalTable: "Packages",
                principalColumn: "Id");
        }
    }
}
