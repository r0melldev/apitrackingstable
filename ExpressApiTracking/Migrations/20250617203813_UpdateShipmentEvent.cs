using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpressApiTracking.Migrations
{
    /// <inheritdoc />
    public partial class UpdateShipmentEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "service_response",
                table: "shipment_event",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_shipment_event_shipment_id",
                table: "shipment_event",
                column: "shipment_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_shipment_event_shipment_id",
                table: "shipment_event");

            migrationBuilder.DropColumn(
                name: "service_response",
                table: "shipment_event");
        }
    }
}
