using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatientManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class newDataAddedNow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Disable FK checks (must be outside transaction)
            migrationBuilder.Sql("PRAGMA foreign_keys = OFF;");

            // Step 2: Create Users table first
            migrationBuilder.Sql(@"
        CREATE TABLE IF NOT EXISTS ""Users"" (
            ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Users"" PRIMARY KEY AUTOINCREMENT,
            ""Email"" TEXT NOT NULL,
            ""PasswordHash"" TEXT NOT NULL,
            ""FirstName"" TEXT NOT NULL,
            ""LastName"" TEXT NOT NULL,
            ""Status"" TEXT NOT NULL,
            ""Age"" INTEGER NOT NULL,
            ""Role"" INTEGER NOT NULL
        );");

            // Step 3: Create new Patients table with Email + nullable UserId
            migrationBuilder.Sql(@"
        CREATE TABLE ""ef_temp_Patients"" (
            ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Patients"" PRIMARY KEY AUTOINCREMENT,
            ""Age"" INTEGER NOT NULL,
            ""Email"" TEXT NOT NULL DEFAULT '',
            ""FirstName"" TEXT NOT NULL,
            ""LastName"" TEXT NOT NULL,
            ""Status"" INTEGER NOT NULL,
            ""UserId"" INTEGER NULL,
            CONSTRAINT ""FK_Patients_Users_UserId"" FOREIGN KEY (""UserId"") 
                REFERENCES ""Users"" (""Id"")
        );");

            // Step 4: Copy existing data — Email defaults to '', UserId defaults to NULL
            migrationBuilder.Sql(@"
        INSERT INTO ""ef_temp_Patients"" (""Id"", ""Age"", ""Email"", ""FirstName"", ""LastName"", ""Status"", ""UserId"")
        SELECT ""Id"", ""Age"", '', ""FirstName"", ""LastName"", ""Status"", NULL
        FROM ""Patients"";");

            // Step 5: Swap tables
            migrationBuilder.Sql(@"DROP TABLE ""Patients"";");
            migrationBuilder.Sql(@"ALTER TABLE ""ef_temp_Patients"" RENAME TO ""Patients"";");

            // Step 6: Create index
            migrationBuilder.Sql(@"
        CREATE INDEX ""IX_Patients_UserId"" ON ""Patients"" (""UserId"");");

            // Step 7: Re-enable FK checks
            migrationBuilder.Sql("PRAGMA foreign_keys = ON;");
        }
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("PRAGMA foreign_keys = OFF;");

            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Users_UserId",
                table: "Patients");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Patients_UserId",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Patients");

            migrationBuilder.Sql("PRAGMA foreign_keys = ON;");

        }
    }
}
