using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ER_core_2.Migrations
{
    /// <inheritdoc />
    public partial class AddRegisterTableAndBadgeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendee_HomeAddresses_AddressId",
                table: "Attendee"
            );

            migrationBuilder.DropTable(name: "AttendeeEvent");

            migrationBuilder.DropPrimaryKey(name: "PK_Attendee", table: "Attendee");

            migrationBuilder.RenameTable(name: "Attendee", newName: "Attendees");

            migrationBuilder.RenameIndex(
                name: "IX_Attendee_AddressId",
                table: "Attendees",
                newName: "IX_Attendees_AddressId"
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()"
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModifiedAt",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()"
            );

            migrationBuilder.AddPrimaryKey(name: "PK_Attendees", table: "Attendees", column: "Id");

            migrationBuilder.CreateTable(
                name: "Badges",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IssuedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETDATE()"
                    ),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttendeeId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Badges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Badges_Attendees_AttendeeId",
                        column: x => x.AttendeeId,
                        principalTable: "Attendees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Registers",
                columns: table => new
                {
                    AttendeeId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    CompletedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETDATE()"
                    ),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registers", x => new { x.AttendeeId, x.EventId });
                    table.ForeignKey(
                        name: "FK_Registers_Attendees_AttendeeId",
                        column: x => x.AttendeeId,
                        principalTable: "Attendees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_Registers_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Badges_AttendeeId",
                table: "Badges",
                column: "AttendeeId",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Registers_EventId",
                table: "Registers",
                column: "EventId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Attendees_HomeAddresses_AddressId",
                table: "Attendees",
                column: "AddressId",
                principalTable: "HomeAddresses",
                principalColumn: "AddressId",
                onDelete: ReferentialAction.Cascade
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendees_HomeAddresses_AddressId",
                table: "Attendees"
            );

            migrationBuilder.DropTable(name: "Badges");

            migrationBuilder.DropTable(name: "Registers");

            migrationBuilder.DropPrimaryKey(name: "PK_Attendees", table: "Attendees");

            migrationBuilder.DropColumn(name: "CreatedAt", table: "Events");

            migrationBuilder.DropColumn(name: "LastModifiedAt", table: "Events");

            migrationBuilder.RenameTable(name: "Attendees", newName: "Attendee");

            migrationBuilder.RenameIndex(
                name: "IX_Attendees_AddressId",
                table: "Attendee",
                newName: "IX_Attendee_AddressId"
            );

            migrationBuilder.AddPrimaryKey(name: "PK_Attendee", table: "Attendee", column: "Id");

            migrationBuilder.CreateTable(
                name: "AttendeeEvent",
                columns: table => new
                {
                    AttendeesId = table.Column<int>(type: "int", nullable: false),
                    EventsId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendeeEvent", x => new { x.AttendeesId, x.EventsId });
                    table.ForeignKey(
                        name: "FK_AttendeeEvent_Attendee_AttendeesId",
                        column: x => x.AttendeesId,
                        principalTable: "Attendee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AttendeeEvent_Events_EventsId",
                        column: x => x.EventsId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AttendeeEvent_EventsId",
                table: "AttendeeEvent",
                column: "EventsId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Attendee_HomeAddresses_AddressId",
                table: "Attendee",
                column: "AddressId",
                principalTable: "HomeAddresses",
                principalColumn: "AddressId",
                onDelete: ReferentialAction.Cascade
            );
        }
    }
}
