using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AISupportWebApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddKnowledgeBaseTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblknowledgebase",
                columns: table => new
                {
                    KnowledgeBaseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Resolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceTicketID = table.Column<int>(type: "int", nullable: true),
                    Tags = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblknowledgebase", x => x.KnowledgeBaseID);
                    table.ForeignKey(
                        name: "FK_tblknowledgebase_tbltickets_SourceTicketID",
                        column: x => x.SourceTicketID,
                        principalTable: "tbltickets",
                        principalColumn: "TicketID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblknowledgebase_CreatedDate",
                table: "tblknowledgebase",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_tblknowledgebase_IsPublished",
                table: "tblknowledgebase",
                column: "IsPublished");

            migrationBuilder.CreateIndex(
                name: "IX_tblknowledgebase_SourceTicketID",
                table: "tblknowledgebase",
                column: "SourceTicketID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblknowledgebase");
        }
    }
}
