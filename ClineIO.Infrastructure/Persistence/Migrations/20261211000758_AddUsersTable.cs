using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClineIO.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            // Copia as credenciais existentes para a nova tabela (mesmo Id da pessoa).
            migrationBuilder.Sql("""
                INSERT INTO "Users" ("Id", "Email", "PasswordHash", "Role", "CreatedOn", "ModifiedOn", "IsDeleted")
                SELECT "Id", lower(trim("Email")), "Password", 'Patient', "CreatedOn", "ModifiedOn", "IsDeleted"
                FROM "Patients";

                INSERT INTO "Users" ("Id", "Email", "PasswordHash", "Role", "CreatedOn", "ModifiedOn", "IsDeleted")
                SELECT "Id", lower(trim("Email")), "Password", 'Professional', "CreatedOn", "ModifiedOn", "IsDeleted"
                FROM "Professionals";
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_Patients_Users_Id",
                table: "Patients",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Professionals_Users_Id",
                table: "Professionals",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "Password",
                table: "Professionals");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "Patients");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Professionals",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Patients",
                type: "text",
                nullable: false,
                defaultValue: "");

            // Devolve as senhas para as tabelas originais antes de remover Users.
            migrationBuilder.Sql("""
                UPDATE "Patients" p SET "Password" = u."PasswordHash" FROM "Users" u WHERE u."Id" = p."Id";
                UPDATE "Professionals" p SET "Password" = u."PasswordHash" FROM "Users" u WHERE u."Id" = p."Id";
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Users_Id",
                table: "Patients");

            migrationBuilder.DropForeignKey(
                name: "FK_Professionals_Users_Id",
                table: "Professionals");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
