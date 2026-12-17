using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.PostgreSQL.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddCashDrawerSessionsAndPaymentMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BusinessDate",
                table: "CashTransactions",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DrawerSessionId",
                table: "CashTransactions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Kind",
                table: "CashTransactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentMethodId",
                table: "CashTransactions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecordedByUserId",
                table: "CashTransactions",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DrawerSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OpenedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OpenedByUserId = table.Column<int>(type: "integer", nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    OpeningCash = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Status = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClosedByUserId = table.Column<int>(type: "integer", nullable: true),
                    ExpectedClosing = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ExpectedCashClosing = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    CountedCash = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    Variance = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CloseNotes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsAutoOpened = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrawerSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DrawerSessions_Users_ClosedByUserId",
                        column: x => x.ClosedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DrawerSessions_Users_OpenedByUserId",
                        column: x => x.OpenedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    IsCash = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.Id);
                });

            // ------------------------------------------------------------------
            // Data step. The three new NOT NULL columns on CashTransactions would
            // otherwise land on existing rows with meaningless defaults ("", 0001-01-01),
            // which would make every historical movement invisible to a date filter and
            // would crash the enum conversion when the drawer page reads them.
            //
            // This rewrites the new columns on existing rows. It changes no amount, no
            // date, no direction and no reference: the money history is untouched.
            // ------------------------------------------------------------------

            // 1. The default method list. Deactivate or rename these in Lookups later;
            //    the ids are what historical movements will point at.
            migrationBuilder.Sql(@"
                INSERT INTO ""PaymentMethods"" (""Name"", ""IsCash"", ""IsActive"", ""SortOrder"")
                SELECT v.name, v.is_cash, true, v.sort_order
                FROM (VALUES
                    ('نقد', true, 1),
                    ('تحويل بنكي', false, 2),
                    ('محفظة إلكترونية', false, 3),
                    ('فيزا', false, 4)
                ) AS v(name, is_cash, sort_order)
                WHERE NOT EXISTS (SELECT 1 FROM ""PaymentMethods"" pm WHERE pm.""Name"" = v.name);
            ");

            // 2. Kind: what the movement actually was, derived from source + direction.
            migrationBuilder.Sql(@"
                UPDATE ""CashTransactions""
                SET ""Kind"" = CASE
                    WHEN ""Source"" = 'Payment' AND ""Direction"" = 'In'  THEN 'Collection'
                    WHEN ""Source"" = 'Payment' AND ""Direction"" = 'Out' THEN 'Reversal'
                    WHEN ""Source"" = 'Deduction' AND ""Direction"" = 'Out' THEN 'Expense'
                    WHEN ""Source"" = 'Deduction' AND ""Direction"" = 'In' THEN 'Reversal'
                    ELSE 'Manual'
                END
                WHERE ""Kind"" IS NULL;
            ");

            // 3. BusinessDate: the centre-local day the money moved, not the UTC date.
            migrationBuilder.Sql(@"
                UPDATE ""CashTransactions""
                SET ""BusinessDate"" = (""DateTime"" AT TIME ZONE 'Africa/Cairo')::date
                WHERE ""BusinessDate"" IS NULL;
            ");

            // 4. Historical movements get the cash method, because the old drawer treated
            //    every movement as one undifferentiated balance. If some of them were
            //    transfers, one statement re-points them (see the delivery notes).
            migrationBuilder.Sql(@"
                UPDATE ""CashTransactions""
                SET ""PaymentMethodId"" = (SELECT ""Id"" FROM ""PaymentMethods"" WHERE ""Name"" = 'نقد' LIMIT 1)
                WHERE ""PaymentMethodId"" IS NULL;
            ");

            // 5. Tighten both columns now that every row carries a real value.
            migrationBuilder.AlterColumn<string>(
                name: "Kind",
                table: "CashTransactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "BusinessDate",
                table: "CashTransactions",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashTransactions_BusinessDate",
                table: "CashTransactions",
                column: "BusinessDate");

            migrationBuilder.CreateIndex(
                name: "IX_CashTransactions_DrawerSessionId",
                table: "CashTransactions",
                column: "DrawerSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_CashTransactions_PaymentMethodId",
                table: "CashTransactions",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_CashTransactions_Source_ReferenceId",
                table: "CashTransactions",
                columns: new[] { "Source", "ReferenceId" });

            migrationBuilder.CreateIndex(
                name: "IX_DrawerSessions_ClosedByUserId",
                table: "DrawerSessions",
                column: "ClosedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DrawerSessions_OpenedAt",
                table: "DrawerSessions",
                column: "OpenedAt");

            migrationBuilder.CreateIndex(
                name: "IX_DrawerSessions_OpenedByUserId",
                table: "DrawerSessions",
                column: "OpenedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DrawerSessions_Status",
                table: "DrawerSessions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_Name",
                table: "PaymentMethods",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CashTransactions_DrawerSessions_DrawerSessionId",
                table: "CashTransactions",
                column: "DrawerSessionId",
                principalTable: "DrawerSessions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CashTransactions_PaymentMethods_PaymentMethodId",
                table: "CashTransactions",
                column: "PaymentMethodId",
                principalTable: "PaymentMethods",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashTransactions_DrawerSessions_DrawerSessionId",
                table: "CashTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CashTransactions_PaymentMethods_PaymentMethodId",
                table: "CashTransactions");

            migrationBuilder.DropTable(
                name: "DrawerSessions");

            migrationBuilder.DropTable(
                name: "PaymentMethods");

            migrationBuilder.DropIndex(
                name: "IX_CashTransactions_BusinessDate",
                table: "CashTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CashTransactions_DrawerSessionId",
                table: "CashTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CashTransactions_PaymentMethodId",
                table: "CashTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CashTransactions_Source_ReferenceId",
                table: "CashTransactions");

            migrationBuilder.DropColumn(
                name: "BusinessDate",
                table: "CashTransactions");

            migrationBuilder.DropColumn(
                name: "DrawerSessionId",
                table: "CashTransactions");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "CashTransactions");

            migrationBuilder.DropColumn(
                name: "PaymentMethodId",
                table: "CashTransactions");

            migrationBuilder.DropColumn(
                name: "RecordedByUserId",
                table: "CashTransactions");
        }
    }
}
