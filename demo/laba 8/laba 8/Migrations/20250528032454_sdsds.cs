using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace laba_8.Migrations
{
    /// <inheritdoc />
    public partial class sdsds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prepod",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Fio = table.Column<string>(type: "nvarchar(55)", maxLength: 55, nullable: false),
                    auditoria = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Prepod__3214EC2701F4C819", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Fio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Number_ticket = table.Column<string>(type: "nvarchar(233)", maxLength: 233, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Student__3214EC27399BF38E", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Predmet",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    title_pred = table.Column<string>(type: "nvarchar(55)", maxLength: 55, nullable: false),
                    description_predm = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    count_hours = table.Column<int>(type: "int", nullable: false),
                    prepod_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Predmet__3214EC273ECDE84A", x => x.ID);
                    table.ForeignKey(
                        name: "FK__Predmet__prepod___398D8EEE",
                        column: x => x.prepod_id,
                        principalTable: "Prepod",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Grooup",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Number_group = table.Column<string>(type: "nvarchar(33)", maxLength: 33, nullable: false),
                    Student_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Grooup__3214EC2798D0CFAD", x => x.ID);
                    table.ForeignKey(
                        name: "FK__Grooup__Student___3E52440B",
                        column: x => x.Student_id,
                        principalTable: "Student",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Special",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Title_special = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    description_special = table.Column<string>(type: "nvarchar(238)", maxLength: 238, nullable: false),
                    grooup_id = table.Column<int>(type: "int", nullable: true),
                    predmet_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Special__3214EC27F270B81D", x => x.ID);
                    table.ForeignKey(
                        name: "FK__Special__grooup___412EB0B6",
                        column: x => x.grooup_id,
                        principalTable: "Grooup",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__Special__predmet__4222D4EF",
                        column: x => x.predmet_id,
                        principalTable: "Predmet",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Facultet",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Title_facult = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    description_facult = table.Column<string>(type: "nvarchar(238)", maxLength: 238, nullable: false),
                    special_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Facultet__3214EC2709A53394", x => x.ID);
                    table.ForeignKey(
                        name: "FK__Facultet__specia__44FF419A",
                        column: x => x.special_id,
                        principalTable: "Special",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Univer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Name_univer = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    City = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    facult_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Univer__3214EC276444410C", x => x.ID);
                    table.ForeignKey(
                        name: "FK__Univer__facult_i__47DBAE45",
                        column: x => x.facult_id,
                        principalTable: "Facultet",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Facultet_special_id",
                table: "Facultet",
                column: "special_id");

            migrationBuilder.CreateIndex(
                name: "IX_Grooup_Student_id",
                table: "Grooup",
                column: "Student_id");

            migrationBuilder.CreateIndex(
                name: "IX_Predmet_prepod_id",
                table: "Predmet",
                column: "prepod_id");

            migrationBuilder.CreateIndex(
                name: "IX_Special_grooup_id",
                table: "Special",
                column: "grooup_id");

            migrationBuilder.CreateIndex(
                name: "IX_Special_predmet_id",
                table: "Special",
                column: "predmet_id");

            migrationBuilder.CreateIndex(
                name: "IX_Univer_facult_id",
                table: "Univer",
                column: "facult_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Univer");

            migrationBuilder.DropTable(
                name: "Facultet");

            migrationBuilder.DropTable(
                name: "Special");

            migrationBuilder.DropTable(
                name: "Grooup");

            migrationBuilder.DropTable(
                name: "Predmet");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Prepod");
        }
    }
}
