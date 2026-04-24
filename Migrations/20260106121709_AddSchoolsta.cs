using Microsoft.EntityFrameworkCore.Migrations;

namespace E_LEARNP.Migrations
{
    public partial class AddSchoolsta : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop old string column from Questns
            migrationBuilder.DropColumn(
                name: "School",
                table: "Questns");

            // Add SchoolId columns with default value 1
            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "Teachers",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "Questns",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Admins",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Admins",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Admins",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SchoolId",
                table: "Admins",
                nullable: false,
                defaultValue: 1);

            // Seed a default school if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Schools WHERE Id = 1)
                BEGIN
                    INSERT INTO Schools (Id, Name) VALUES (1, 'Default School')
                END
            ");

            // Update existing rows to point to default school
            migrationBuilder.Sql("UPDATE Teachers SET SchoolId = 1 WHERE SchoolId = 0");
            migrationBuilder.Sql("UPDATE Questns SET SchoolId = 1 WHERE SchoolId = 0");
            migrationBuilder.Sql("UPDATE Admins SET SchoolId = 1 WHERE SchoolId = 0");

            // Create indexes
            migrationBuilder.CreateIndex(
                name: "IX_Teachers_SchoolId",
                table: "Teachers",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Questns_SchoolId",
                table: "Questns",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Admins_SchoolId",
                table: "Admins",
                column: "SchoolId");

            // Add foreign keys
            migrationBuilder.AddForeignKey(
                name: "FK_Admins_Schools_SchoolId",
                table: "Admins",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Questns_Schools_SchoolId",
                table: "Questns",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_Schools_SchoolId",
                table: "Teachers",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop foreign keys
            migrationBuilder.DropForeignKey(
                name: "FK_Admins_Schools_SchoolId",
                table: "Admins");

            migrationBuilder.DropForeignKey(
                name: "FK_Questns_Schools_SchoolId",
                table: "Questns");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_Schools_SchoolId",
                table: "Teachers");

            // Drop indexes
            migrationBuilder.DropIndex(
                name: "IX_Teachers_SchoolId",
                table: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_Questns_SchoolId",
                table: "Questns");

            migrationBuilder.DropIndex(
                name: "IX_Admins_SchoolId",
                table: "Admins");

            // Drop added columns
            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Questns");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "SchoolId",
                table: "Admins");

            // Restore old School column in Questns
            migrationBuilder.AddColumn<string>(
                name: "School",
                table: "Questns",
                type: "nvarchar(35)",
                maxLength: 35,
                nullable: true);

            // Optionally remove default school
            migrationBuilder.Sql("DELETE FROM Schools WHERE Id = 1 AND Name = 'Default School'");
        }
    }
}
