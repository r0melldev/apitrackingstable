using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpressApiTracking.Migrations
{
    /// <inheritdoc />
    public partial class CheckpointStatusTranslation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "checkpoint_status_translation",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    checkpoint_status_id = table.Column<long>(type: "bigint", nullable: false),
                    field_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    language_code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    localization = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_checkpoint_status_translation", x => x.id);
                    table.ForeignKey(
                        name: "FK_checkpoint_status_translation_checkpoint_status_checkpoint_status_id",
                        column: x => x.checkpoint_status_id,
                        principalTable: "checkpoint_status",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_checkpoint_status_translation_checkpoint_status_id",
                table: "checkpoint_status_translation",
                column: "checkpoint_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_checkpoint_status_translation_checkpoint_status_id_language_code_field_name",
                table: "checkpoint_status_translation",
                columns: new[] { "checkpoint_status_id", "language_code", "field_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_checkpoint_status_translation_field_name",
                table: "checkpoint_status_translation",
                column: "field_name");

            migrationBuilder.CreateIndex(
                name: "IX_checkpoint_status_translation_language_code",
                table: "checkpoint_status_translation",
                column: "language_code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "checkpoint_status_translation");
        }
    }
}
