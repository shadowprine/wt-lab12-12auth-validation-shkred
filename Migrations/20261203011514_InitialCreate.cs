using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WtLab12Music.Razor.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "wt12");

            migrationBuilder.CreateTable(
                name: "Tracks",
                schema: "wt12",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'8', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ArtistName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AlbumTitle = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Genre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: false),
                    IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                    TrackType = table.Column<string>(type: "text", nullable: false),
                    ReleaseYear = table.Column<int>(type: "integer", nullable: false),
                    CoverImage = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tracks", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "wt12",
                table: "Tracks",
                columns: new[] { "Id", "AlbumTitle", "ArtistName", "CoverImage", "Description", "DurationSeconds", "Genre", "IsAvailable", "ReleaseYear", "Title", "TrackType" },
                values: new object[,]
                {
                    { 1, "City Lights", "Neon Horizon", "/images/covers/city-lights.svg", "", 214, "Electronic", true, 2024, "City Lights", "Обычный трек" },
                    { 2, "Blue Waves", "Luna Vale", "/images/covers/blue-waves.svg", "", 203, "Pop", true, 2023, "Blue Waves", "Студийная запись" },
                    { 3, "City Lights", "Neon Horizon", "/images/covers/night-drive.svg", "", 312, "Electronic", true, 2025, "Night Drive Live", "Концертная запись" },
                    { 4, "Blue Waves", "Luna Vale", "/images/covers/blue-waves-remix.svg", "", 226, "Pop", true, 2025, "Blue Waves Remix", "Ремикс" },
                    { 5, "First Light", "The Echoes", "/images/covers/first-light.svg", "", 185, "Rock", true, 2022, "First Light", "Обычный трек" },
                    { 6, "Blue Waves", "Luna Vale", "/images/covers/golden-hour.svg", "", 198, "Pop", true, 2024, "Golden Hour", "Студийная запись" },
                    { 7, "First Light", "The Echoes", "/images/covers/northern-sky.svg", "", 275, "Rock", false, 2021, "Northern Sky", "Концертная запись" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tracks",
                schema: "wt12");
        }
    }
}
