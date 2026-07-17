using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatesOnExamAndPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExamResults_ExamId",
                table: "ExamResults");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPct",
                table: "StudentGroupAggregations",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "EnrolledAt",
                table: "StudentGroupAggregations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsScholarship",
                table: "StudentGroupAggregations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ScholarshipReason",
                table: "StudentGroupAggregations",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "Payments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeactivatedAt",
                table: "Groups",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Groups",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "PassPercentage",
                table: "Exams",
                type: "int",
                nullable: false,
                defaultValue: 50);

            migrationBuilder.AddColumn<int>(
                name: "AttemptNumber",
                table: "ExamResults",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "PaymentSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DueDays = table.Column<int>(type: "int", nullable: false, defaultValue: 7)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentSettings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_GroupId",
                table: "Payments",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Year_Month",
                table: "Payments",
                columns: new[] { "Year", "Month" });

            migrationBuilder.CreateIndex(
                name: "IX_ExamResults_ExamId_StudentId",
                table: "ExamResults",
                columns: new[] { "ExamId", "StudentId" });

            // Added WITH NOCHECK: existing Payments rows have GroupId = 0 (the column default),
            // which matches no real Group and would otherwise fail FK validation on old data.
            // New/updated rows are still validated normally going forward.
            migrationBuilder.Sql(@"
                ALTER TABLE [Payments] WITH NOCHECK
                ADD CONSTRAINT [FK_Payments_Groups_GroupId]
                FOREIGN KEY ([GroupId]) REFERENCES [Groups] ([Id])
                ON DELETE NO ACTION;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Groups_GroupId",
                table: "Payments");

            migrationBuilder.DropTable(
                name: "PaymentSettings");

            migrationBuilder.DropIndex(
                name: "IX_Payments_GroupId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_Year_Month",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_ExamResults_ExamId_StudentId",
                table: "ExamResults");

            migrationBuilder.DropColumn(
                name: "DiscountPct",
                table: "StudentGroupAggregations");

            migrationBuilder.DropColumn(
                name: "EnrolledAt",
                table: "StudentGroupAggregations");

            migrationBuilder.DropColumn(
                name: "IsScholarship",
                table: "StudentGroupAggregations");

            migrationBuilder.DropColumn(
                name: "ScholarshipReason",
                table: "StudentGroupAggregations");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "DeactivatedAt",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "PassPercentage",
                table: "Exams");

            migrationBuilder.DropColumn(
                name: "AttemptNumber",
                table: "ExamResults");

            migrationBuilder.CreateIndex(
                name: "IX_ExamResults_ExamId",
                table: "ExamResults",
                column: "ExamId");
        }
    }
}