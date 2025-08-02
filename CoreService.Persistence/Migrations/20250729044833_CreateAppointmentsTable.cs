using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreService.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAppointmentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ClientName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ClientPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ClientEmail = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    DateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    User = table.Column<int>(type: "integer", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "agendado"),
                    BusinessId = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    AwaitingResponseSince = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    HumanConfirmationDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RescheduledTo = table.Column<string>(type: "text", nullable: true),
                    RescheduledFrom = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    ArchivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ArchiveReason = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ArchivedBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "system"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.CheckConstraint("CK_Appointment_Status", "\"Status\" IN ('agendado', 'confirmado', 'realizado', 'cancelado', 'não compareceu', 'nao compareceu', 'reagendado', 'aguardando_resposta_humana')");
                    table.ForeignKey(
                        name: "FK_Appointments_Appointments_RescheduledFrom",
                        column: x => x.RescheduledFrom,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Appointments_Appointments_RescheduledTo",
                        column: x => x.RescheduledTo,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_RescheduledFrom",
                table: "Appointments",
                column: "RescheduledFrom");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_RescheduledTo",
                table: "Appointments",
                column: "RescheduledTo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");
        }
    }
}
