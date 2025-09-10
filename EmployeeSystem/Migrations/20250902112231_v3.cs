using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeSystem.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DeptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeptName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DeptId);
                });

            migrationBuilder.CreateTable(
                name: "Jobtitles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobtitles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    JobTitleId = table.Column<int>(type: "int", nullable: false),
                    ProfileImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "DeptId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Employees_Jobtitles_JobTitleId",
                        column: x => x.JobTitleId,
                        principalTable: "Jobtitles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DeptId", "DeptName" },
                values: new object[,]
                {
                    { 1, "SD" },
                    { 2, "UI" },
                    { 3, "Mob" },
                    { 4, "Network" }
                });

            migrationBuilder.InsertData(
                table: "Jobtitles",
                columns: new[] { "Id", "Title" },
                values: new object[,]
                {
                    { 1, "Software Developer" },
                    { 2, "UI Designer" },
                    { 3, "Mobile Developer" },
                    { 4, "Network Engineer" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "DepartmentId", "Email", "FullName", "HireDate", "JobTitleId", "Phone", "ProfileImagePath", "Salary" },
                values: new object[,]
                {
                    { 1, 1, "M7mdmkrm.0@gmail.com", "Mohamed Mkram", new DateTime(2004, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "01158906986", "c/Src/img", 5000.00m },
                    { 2, 2, "Monasaid@gmail.com", "Mona Said", new DateTime(2004, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "01158906986", "c/Src/img", 7000.00m },
                    { 3, 3, "YoussefGamal@gmail.com", "Youssef Gamal", new DateTime(2004, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "01158906986", "c/Src/img", 6200.00m },
                    { 4, 1, "SaraFathi@gmail.com", "Sara Fathy", new DateTime(2004, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "01158906986", "c/Src/img", 4500.00m },
                    { 5, 2, "KhaledNour@gmail.com", "Khaled Nour", new DateTime(2004, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "01158906986", "c/Src/img", 9500.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_JobTitleId",
                table: "Employees",
                column: "JobTitleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Jobtitles");
        }
    }
}
