using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GutenbergAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GutendexBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Formats",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImageJpeg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextPlain = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Formats", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "GetGutendexBooks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Formatid = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GetGutendexBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GetGutendexBooks_Formats_Formatid",
                        column: x => x.Formatid,
                        principalTable: "Formats",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GutendexBookId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.id);
                    table.ForeignKey(
                        name: "FK_Author_GetGutendexBooks_GutendexBookId",
                        column: x => x.GutendexBookId,
                        principalTable: "GetGutendexBooks",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Author_GutendexBookId",
                table: "Author",
                column: "GutendexBookId");

            migrationBuilder.CreateIndex(
                name: "IX_GetGutendexBooks_Formatid",
                table: "GetGutendexBooks",
                column: "Formatid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.DropTable(
                name: "GetGutendexBooks");

            migrationBuilder.DropTable(
                name: "Formats");
        }
    }
}
