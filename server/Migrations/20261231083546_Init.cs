using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollabBoard.Server.Migrations;

/// <inheritdoc />
public partial class _20261231083546_Init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Nick = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                TokenHash = table.Column<byte[]>(type: "bytea", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Boards",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                LastSeq = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Boards", x => x.Id);
                table.ForeignKey(
                    name: "FK_Boards_Users_OwnerId",
                    column: x => x.OwnerId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Boards_OwnerId",
            table: "Boards",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_Boards_UpdatedAt",
            table: "Boards",
            column: "UpdatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_Users_TokenHash",
            table: "Users",
            column: "TokenHash",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Boards");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
