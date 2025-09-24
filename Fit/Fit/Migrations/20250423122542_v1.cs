
#nullable disable

using Microsoft.EntityFrameworkCore.Migrations;

namespace Fit.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Клиент",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    логин = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    пароль = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ФИО = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Датарождения = table.Column<DateOnly>(name: "Дата рождения", type: "date", nullable: false),
                    Номеравтомобиля = table.Column<string>(name: "Номер автомобиля", type: "varchar(9)", unicode: false, maxLength: 9, nullable: false),
                    Телефон = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    email = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    номерстраховогополиса = table.Column<int>(name: "номер страхового полиса", type: "int", nullable: false),
                    idмаркиавтомобиля = table.Column<int>(name: "id марки автомобиля", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Клиент_id_primary", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Марка автомобиля",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    Названиекомпании = table.Column<string>(name: "Название компании", type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Адрес = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Странапроизводителя = table.Column<string>(name: "Страна производителя", type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Марка автомобиля_id_primary", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Механик",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    Логин = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Пароль = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    ФИО = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Последняядатаивремявхода = table.Column<DateTime>(name: "Последняя дата и время входа", type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Механик_id_primary", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Услуги",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    Наименование = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Стоимость = table.Column<int>(type: "int", nullable: false),
                    Сроквыполнения = table.Column<string>(name: "Срок выполнения", type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Описание = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Услуги_id_primary", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__3214EC07CCC6890A", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Заказ",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    idклиента = table.Column<int>(name: "id клиента", type: "int", nullable: false),
                    Статусзаказа = table.Column<string>(name: "Статус заказа", type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Датасоздания = table.Column<DateTime>(name: "Дата создания", type: "datetime", nullable: false),
                    Времявыполнения = table.Column<int>(name: "Время выполнения", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Заказ_id_primary", x => x.id);
                    table.ForeignKey(
                        name: "Заказ_id клиента_foreign",
                        column: x => x.idклиента,
                        principalTable: "Клиент",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Авто клиента",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    idклиента = table.Column<int>(name: "id клиента", type: "int", nullable: false),
                    idмаркиавтомобиля = table.Column<int>(name: "id марки автомобиля", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Авто клиента_id_primary", x => x.id);
                    table.ForeignKey(
                        name: "Авто клиента_id клиента_foreign",
                        column: x => x.idклиента,
                        principalTable: "Клиент",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "Авто клиента_id марки автомобиля_foreign",
                        column: x => x.idмаркиавтомобиля,
                        principalTable: "Марка автомобиля",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Механик-услуги",
                columns: table => new
                {
                    idмеханика = table.Column<int>(name: "id механика", type: "int", nullable: false),
                    idуслуги = table.Column<int>(name: "id услуги", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "Механик_услуги_id механика_foreign",
                        column: x => x.idмеханика,
                        principalTable: "Механик",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "Механик_услуги_id услуги_foreign",
                        column: x => x.idуслуги,
                        principalTable: "Услуги",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Оказанные услуги",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    idуслуги = table.Column<int>(name: "id услуги", type: "int", nullable: false),
                    idмеханика = table.Column<int>(name: "id механика", type: "int", nullable: false),
                    Датапоступления = table.Column<DateTime>(name: "Дата поступления", type: "datetime", nullable: false),
                    Датавыполнения = table.Column<DateTime>(name: "Дата выполнения", type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("Оказанные услуги_id_primary", x => x.id);
                    table.ForeignKey(
                        name: "Оказанные услуги_id механика_foreign",
                        column: x => x.idмеханика,
                        principalTable: "Механик",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "Оказанные услуги_id услуги_foreign",
                        column: x => x.idуслуги,
                        principalTable: "Услуги",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Заказ-услуга",
                columns: table => new
                {
                    idуслуги = table.Column<int>(name: "id услуги", type: "int", nullable: false),
                    idзаказа = table.Column<int>(name: "id заказа", type: "int", nullable: false),
                    Статусуслуги = table.Column<string>(name: "Статус услуги", type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "Заказ_услуга_id заказа_foreign",
                        column: x => x.idзаказа,
                        principalTable: "Заказ",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "Заказ_услуга_id услуги_foreign",
                        column: x => x.idуслуги,
                        principalTable: "Услуги",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Авто клиента_id клиента",
                table: "Авто клиента",
                column: "id клиента");

            migrationBuilder.CreateIndex(
                name: "IX_Авто клиента_id марки автомобиля",
                table: "Авто клиента",
                column: "id марки автомобиля");

            migrationBuilder.CreateIndex(
                name: "IX_Заказ_id клиента",
                table: "Заказ",
                column: "id клиента");

            migrationBuilder.CreateIndex(
                name: "IX_Заказ-услуга_id заказа",
                table: "Заказ-услуга",
                column: "id заказа");

            migrationBuilder.CreateIndex(
                name: "IX_Заказ-услуга_id услуги",
                table: "Заказ-услуга",
                column: "id услуги");

            migrationBuilder.CreateIndex(
                name: "IX_Механик-услуги_id механика",
                table: "Механик-услуги",
                column: "id механика");

            migrationBuilder.CreateIndex(
                name: "IX_Механик-услуги_id услуги",
                table: "Механик-услуги",
                column: "id услуги");

            migrationBuilder.CreateIndex(
                name: "IX_Оказанные услуги_id механика",
                table: "Оказанные услуги",
                column: "id механика");

            migrationBuilder.CreateIndex(
                name: "IX_Оказанные услуги_id услуги",
                table: "Оказанные услуги",
                column: "id услуги");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__536C85E4AAEB0F75",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Авто клиента");

            migrationBuilder.DropTable(
                name: "Заказ-услуга");

            migrationBuilder.DropTable(
                name: "Механик-услуги");

            migrationBuilder.DropTable(
                name: "Оказанные услуги");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Марка автомобиля");

            migrationBuilder.DropTable(
                name: "Заказ");

            migrationBuilder.DropTable(
                name: "Механик");

            migrationBuilder.DropTable(
                name: "Услуги");

            migrationBuilder.DropTable(
                name: "Клиент");
        }
    }
}
