using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreService.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateProfessionalServicesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProfessionalServices",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ServiceId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    BusinessId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfessionalServices", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AvailabilityBreaks_AvailabilityRuleId",
                table: "AvailabilityBreaks",
                column: "AvailabilityRuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AvailabilityBreaks_ProfessionalAvailabilityRules_Availabili~",
                table: "AvailabilityBreaks",
                column: "AvailabilityRuleId",
                principalTable: "ProfessionalAvailabilityRules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AvailabilityBreaks_ProfessionalAvailabilityRules_Availabili~",
                table: "AvailabilityBreaks");

            migrationBuilder.DropTable(
                name: "ProfessionalServices");

            migrationBuilder.DropIndex(
                name: "IX_AvailabilityBreaks_AvailabilityRuleId",
                table: "AvailabilityBreaks");
        }
    }
}
