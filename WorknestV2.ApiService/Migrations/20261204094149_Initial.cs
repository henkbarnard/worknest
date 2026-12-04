using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorknestV2.ApiService.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketLinks_Tickets_SourceTicketId",
                table: "TicketLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketLinks_Tickets_TargetTicketId",
                table: "TicketLinks");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketLinks_Tickets_SourceTicketId",
                table: "TicketLinks",
                column: "SourceTicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketLinks_Tickets_TargetTicketId",
                table: "TicketLinks",
                column: "TargetTicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketLinks_Tickets_SourceTicketId",
                table: "TicketLinks");

            migrationBuilder.DropForeignKey(
                name: "FK_TicketLinks_Tickets_TargetTicketId",
                table: "TicketLinks");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketLinks_Tickets_SourceTicketId",
                table: "TicketLinks",
                column: "SourceTicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TicketLinks_Tickets_TargetTicketId",
                table: "TicketLinks",
                column: "TargetTicketId",
                principalTable: "Tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
