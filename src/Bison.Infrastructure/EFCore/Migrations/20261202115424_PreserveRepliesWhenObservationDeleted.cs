using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bison.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class PreserveRepliesWhenObservationDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Observations_ObservationPostId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Proposals_Observations_ObservationPostId",
                table: "Proposals");

            migrationBuilder.AlterColumn<long>(
                name: "ObservationPostId",
                table: "Proposals",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<long>(
                name: "ObservationPostId",
                table: "Comments",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Observations_ObservationPostId",
                table: "Comments",
                column: "ObservationPostId",
                principalTable: "Observations",
                principalColumn: "PostId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Proposals_Observations_ObservationPostId",
                table: "Proposals",
                column: "ObservationPostId",
                principalTable: "Observations",
                principalColumn: "PostId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Observations_ObservationPostId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Proposals_Observations_ObservationPostId",
                table: "Proposals");

            migrationBuilder.AlterColumn<long>(
                name: "ObservationPostId",
                table: "Proposals",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "ObservationPostId",
                table: "Comments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Observations_ObservationPostId",
                table: "Comments",
                column: "ObservationPostId",
                principalTable: "Observations",
                principalColumn: "PostId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Proposals_Observations_ObservationPostId",
                table: "Proposals",
                column: "ObservationPostId",
                principalTable: "Observations",
                principalColumn: "PostId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
