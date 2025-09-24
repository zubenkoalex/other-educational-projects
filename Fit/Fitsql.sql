CREATE TABLE "Клиент"(
    "id" INT NOT NULL,
    "логин" VARCHAR(50) NOT NULL,
    "пароль" VARCHAR(50) NOT NULL,
    "ФИО" VARCHAR(50) NOT NULL,
    "Дата рождения" DATE NOT NULL,
    "Номер автомобиля" VARCHAR(9) NOT NULL,
    "Телефон" VARCHAR(11) NOT NULL,
    "email" VARCHAR(50) NOT NULL,
    "номер страхового полиса" INT NOT NULL,
    "id марки автомобиля" INT NOT NULL
);
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash VARBINARY(MAX) NOT NULL,
    PasswordSalt VARBINARY(MAX) NOT NULL,
    Role NVARCHAR(10) NOT NULL CHECK (Role IN ('Admin', 'Mechanic', 'Client'))
);
ALTER TABLE
    "Клиент" ADD CONSTRAINT "Клиент_id_primary" PRIMARY KEY("id");
CREATE TABLE "Услуги"(
    "id" INT NOT NULL,
    "Наименование" VARCHAR(50) NOT NULL,
    "Стоимость" INT NOT NULL,
    "Срок выполнения" VARCHAR(50) NOT NULL,
    "Описание" VARCHAR(50) NOT NULL
);
ALTER TABLE
    "Услуги" ADD CONSTRAINT "Услуги_id_primary" PRIMARY KEY("id");
CREATE TABLE "Заказ"(
    "id" INT NOT NULL,
    "id клиента" INT NOT NULL,
    "Статус заказа" VARCHAR(50) NOT NULL,
    "Дата создания" DATETIME NOT NULL,
    "Время выполнения" INT NOT NULL
);
ALTER TABLE
    "Заказ" ADD CONSTRAINT "Заказ_id_primary" PRIMARY KEY("id");
CREATE TABLE "Оказанные услуги"(
    "id" BIGINT NOT NULL,
    "id услуги" INT NOT NULL,
    "id механика" INT NOT NULL,
    "Дата поступления" DATETIME NOT NULL,
    "Дата выполнения" DATETIME NOT NULL
);
ALTER TABLE
    "Оказанные услуги" ADD CONSTRAINT "Оказанные услуги_id_primary" PRIMARY KEY("id");
CREATE TABLE "Механик"(
    "id" INT NOT NULL,
    "Логин" VARCHAR(50) NOT NULL,
    "Пароль" VARCHAR(50) NOT NULL,
    "ФИО" VARCHAR(50) NOT NULL,
    "Последняя дата и время входа" DATETIME NOT NULL
);
ALTER TABLE
    "Механик" ADD CONSTRAINT "Механик_id_primary" PRIMARY KEY("id");
CREATE TABLE "Механик-услуги"(
    "id механика" INT NOT NULL,
    "id услуги" INT NOT NULL
);
CREATE TABLE "Администратор"(
    "id" INT NOT NULL,
    "Логин" VARCHAR(50) NOT NULL,
    "Пароль" VARCHAR(50) NOT NULL
);
ALTER TABLE
    "Администратор" ADD CONSTRAINT "Администратор_id_primary" PRIMARY KEY("id");
CREATE TABLE "Заказ-услуга"(
    "id услуги" INT NOT NULL,
    "id заказа" INT NOT NULL,
    "Статус услуги" VARCHAR(50) NOT NULL
);
CREATE TABLE "Марка автомобиля"(
    "id" INT NOT NULL,
    "Название компании" VARCHAR(50) NOT NULL,
    "Адрес" VARCHAR(50) NOT NULL,
    "Страна производителя" VARCHAR(50) NOT NULL
);
ALTER TABLE
    "Марка автомобиля" ADD CONSTRAINT "Марка автомобиля_id_primary" PRIMARY KEY("id");
CREATE TABLE "Авто клиента"(
    "id" INT NOT NULL,
    "id клиента" INT NOT NULL,
    "id марки автомобиля" INT NOT NULL
);
ALTER TABLE
    "Авто клиента" ADD CONSTRAINT "Авто клиента_id_primary" PRIMARY KEY("id");
ALTER TABLE
    "Оказанные услуги" ADD CONSTRAINT "Оказанные услуги_id услуги_foreign" FOREIGN KEY("id услуги") REFERENCES "Услуги"("id");
ALTER TABLE
    "Механик-услуги" ADD CONSTRAINT "Механик_услуги_id механика_foreign" FOREIGN KEY("id механика") REFERENCES "Механик"("id");
ALTER TABLE
    "Оказанные услуги" ADD CONSTRAINT "Оказанные услуги_id механика_foreign" FOREIGN KEY("id механика") REFERENCES "Механик"("id");
ALTER TABLE
    "Механик-услуги" ADD CONSTRAINT "Механик_услуги_id услуги_foreign" FOREIGN KEY("id услуги") REFERENCES "Услуги"("id");
ALTER TABLE
    "Авто клиента" ADD CONSTRAINT "Авто клиента_id клиента_foreign" FOREIGN KEY("id клиента") REFERENCES "Клиент"("id");
ALTER TABLE
    "Заказ-услуга" ADD CONSTRAINT "Заказ_услуга_id услуги_foreign" FOREIGN KEY("id услуги") REFERENCES "Услуги"("id");
ALTER TABLE
    "Авто клиента" ADD CONSTRAINT "Авто клиента_id марки автомобиля_foreign" FOREIGN KEY("id марки автомобиля") REFERENCES "Марка автомобиля"("id");
ALTER TABLE
    "Заказ-услуга" ADD CONSTRAINT "Заказ_услуга_id заказа_foreign" FOREIGN KEY("id заказа") REFERENCES "Заказ"("id");
ALTER TABLE
    "Заказ" ADD CONSTRAINT "Заказ_id клиента_foreign" FOREIGN KEY("id клиента") REFERENCES "Клиент"("id");



use Fit

INSERT INTO "Марка автомобиля" ("id", "Название компании", "Адрес", "Страна производителя")
VALUES
(1, 'Toyota', '1 Toyota Plaza, Torrance, CA', 'Япония'),
(2, 'Ford', 'Dearborn, Michigan', 'США'),
(3, 'Volkswagen', 'Wolfsburg, Германия', 'Германия'),
(4, 'Lada', 'ул. Южнопортовая, Москва', 'Россия');

INSERT INTO Услуги (id,Наименование, Стоимость, [Срок выполнения], Описание)
VALUES 
    (1,'Замена масла', 2000, '1 час', 'Полная замена моторного масла и фильтра'),
    (2,'Диагностика двигателя', 3500, '2 часа', 'Комплексная проверка систем двигателя'),
    (3,'Ремонт тормозов', 5000, '3 часа', 'Замена колодок и дисков');

INSERT INTO Users ( Username, PasswordHash, PasswordSalt, Role)
VALUES 
    ('admin', 
     CONVERT(varbinary(max), 'a1b2c3d4', 0), 
     CONVERT(varbinary(max), 's1a2l3t', 0), 
     'Admin'),
    ('mechanic1', 
     CONVERT(varbinary(max), 'e5f6g7h8', 0), 
     CONVERT(varbinary(max), 's2a3l4t', 0), 
     'Mechanic'),
    ('client1', 
     CONVERT(varbinary(max), 'i9j0k1l2', 0), 
     CONVERT(varbinary(max), 's3a4l5t', 0), 
     'Client');

	 use Fit
	 INSERT INTO Клиент (id, логин, пароль, ФИО, [Дата рождения], [Номер автомобиля], Телефон, email, [номер страхового полиса], [id марки автомобиля])
VALUES 
    (1,'ivanov', 'pass123', 'Иванов Иван Иванович', '1990-05-15', 'A123BC', '+79161234', 'ivanov@mail.ru', '001', 1),
    (2, 'petrov', 'qwerty', 'Петров Петр Петрович', '1985-08-20', 'B456DE', '+79035556', 'petrov@gmail.com', '002', 2);
use Fit
INSERT INTO Механик (id,Логин, Пароль, ФИО, [Последняя дата и время входа])
VALUES 
    (1,'mike', 'mikepass', 'Сидоров Михаил Алексеевич', '31-12-2023 23:59:59'),
    (2,'alex', 'alexpass', 'Кузнецов Алексей Дмитриевич', '22-12-2012 23:59:59');
use Fit
INSERT INTO [Авто клиента] (id,[id клиента], [id марки автомобиля])
VALUES 
    (1,1, 1), -- Иванов > Toyota
    (2,2, 2); -- Петров > BMW
use Fit
INSERT INTO [Механик-услуги] ([id механика], [id услуги])
VALUES 
    (1, 1), -- Сидоров > Замена масла
    (1, 2), -- Сидоров > Диагностика
    (2, 3); -- Алексей > Ремонт тормозов

use Fit
INSERT INTO Заказ (id,[id клиента], [Статус заказа], [Дата создания], [Время выполнения])
VALUES 
    (1,1, 'В обработке', '21-10-2023 10:00:00', 3),
    (2,2, 'Завершен', '20-10-2023 15:30:00', 2);

use Fit
INSERT INTO [Заказ-услуга]([id услуги], [id заказа], [Статус услуги])
VALUES 
    (1, 1, 'В работе'), -- Замена масла для заказа 1
    (3, 2, 'Выполнено'); -- Ремонт тормозов для заказа 2

use Fit
INSERT INTO [Оказанные услуги] (id, [id услуги], [id механика], [Дата поступления], [Дата выполнения])
VALUES 
    (1,1, 1, '20-10-2023 10:00:00', '20-10-2023 16:00:00'),
    (2,3, 2, '20-10-2023 10:30:00', '20-10-2023 12:00:00');
