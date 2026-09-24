using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddJewelBank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Idempotente: bancos criados antes desta migration já podem ter a coluna
            // "JewelBankId" (adicionada à mão quando o Jewel Bank entrou). Bancos novos não têm.
            migrationBuilder.Sql(@"ALTER TABLE data.""Account"" ADD COLUMN IF NOT EXISTS ""JewelBankId"" uuid NULL;");
            migrationBuilder.Sql(@"CREATE UNIQUE INDEX IF NOT EXISTS ""IX_Account_JewelBankId"" ON data.""Account"" (""JewelBankId"");");
            migrationBuilder.Sql(@"
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint c
        JOIN pg_attribute a ON a.attrelid = c.conrelid AND a.attnum = ANY (c.conkey)
        WHERE c.conrelid = 'data.""Account""'::regclass AND c.contype = 'f' AND a.attname = 'JewelBankId')
    THEN
        ALTER TABLE data.""Account"" ADD CONSTRAINT ""FK_Account_ItemStorage_JewelBankId""
            FOREIGN KEY (""JewelBankId"") REFERENCES data.""ItemStorage"" (""Id"") ON DELETE CASCADE;
    END IF;
END $$;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Account_ItemStorage_JewelBankId",
                schema: "data",
                table: "Account");

            migrationBuilder.DropIndex(
                name: "IX_Account_JewelBankId",
                schema: "data",
                table: "Account");

            migrationBuilder.DropColumn(
                name: "JewelBankId",
                schema: "data",
                table: "Account");
        }
    }
}
