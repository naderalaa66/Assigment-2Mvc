using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assigment_2Mvc.Migrations
{
    /// <inheritdoc />
    public partial class iteration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_Gymuser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "Varchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Phone = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: false),
                    DateofBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    gender = table.Column<int>(type: "int", nullable: false),
                    joinDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(GETDATE())"),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    aaddress_Building = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    aaddress_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    aaddress_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: true, defaultValueSql: "(GETDATE())"),
                    speciality = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Gymuser", x => x.Id);
                    table.CheckConstraint("checkEmail", "Email Like'_%@_%._%'");
                    table.CheckConstraint("phonecheck", "Phone LIKE '010%' OR Phone LIKE '012%' OR Phone LIKE '015%' OR Phone LIKE '011%'");
                });

            migrationBuilder.CreateTable(
                name: "_Plan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    createdDate = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "(GETDATE())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Plan", x => x.Id);
                    table.CheckConstraint("checkDurationDays", "DurationDays between 1 and 365");
                });

            migrationBuilder.CreateTable(
                name: "_Session",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    TrainerId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Session", x => x.Id);
                    table.CheckConstraint("checkCapacity", "Capacity between 1 and 25 ");
                    table.CheckConstraint("checkDate", "EndDate > StartDate");
                    table.ForeignKey(
                        name: "FK__Session__Gymuser_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "_Gymuser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "memberships",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    PlanId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "(GETDATE())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_memberships", x => x.id);
                    table.ForeignKey(
                        name: "FK_memberships__Gymuser_MemberId",
                        column: x => x.MemberId,
                        principalTable: "_Gymuser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_memberships__Plan_PlanId",
                        column: x => x.PlanId,
                        principalTable: "_Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX__Gymuser_Email",
                table: "_Gymuser",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX__Gymuser_Phone",
                table: "_Gymuser",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX__Session_TrainerId",
                table: "_Session",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_memberships_MemberId",
                table: "memberships",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_memberships_PlanId",
                table: "memberships",
                column: "PlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "_Session");

            migrationBuilder.DropTable(
                name: "memberships");

            migrationBuilder.DropTable(
                name: "_Gymuser");

            migrationBuilder.DropTable(
                name: "_Plan");
        }
    }
}
