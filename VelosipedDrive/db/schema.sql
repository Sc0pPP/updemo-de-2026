-- ==============================================================
-- Скрипт создания базы данных VelosipedDriveDB
-- ООО «ВелосипедДрайв» — магазин по продаже велосипедов (Вариант 2)
-- СУБД: Microsoft SQL Server. Структура соответствует 3НФ,
-- ссылочная целостность обеспечена первичными и внешними ключами.
-- ==============================================================
USE master;
GO
IF DB_ID(N'VelosipedDriveDB') IS NOT NULL
BEGIN
    -- Принудительно завершаем чужие подключения, чтобы удаление не блокировалось
    ALTER DATABASE VelosipedDriveDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE VelosipedDriveDB;
END
GO
CREATE DATABASE VelosipedDriveDB;
GO
USE VelosipedDriveDB;
GO

-- ---------- Справочники (роли, статусы, единицы измерения) ----------
CREATE TABLE Role (
    IDRole      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    RoleName    NVARCHAR(50)      NOT NULL UNIQUE
);
GO
CREATE TABLE OrderStatus (
    IDStatus    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StatusName  NVARCHAR(30)      NOT NULL UNIQUE
);
GO
CREATE TABLE Unit (
    IDUnit      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UnitName    NVARCHAR(20)      NOT NULL UNIQUE
);
GO

-- ---------- Категории, производители, поставщики, пункты выдачи ----------
CREATE TABLE Category (
    IDCategory       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CategoryName     NVARCHAR(100)     NOT NULL UNIQUE
);
GO
CREATE TABLE Manufacturer (
    IDManufacturer   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ManufacturerName NVARCHAR(100)     NOT NULL UNIQUE
);
GO
CREATE TABLE Supplier (
    IDSupplier       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SupplierName     NVARCHAR(100)     NOT NULL UNIQUE
);
GO
CREATE TABLE PickupPoint (
    IDPickupPoint    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Address          NVARCHAR(200)     NOT NULL UNIQUE
);
GO

-- ---------- Пользователи ----------
CREATE TABLE [User] (
    IDUser          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IDRole          INT               NOT NULL REFERENCES Role(IDRole),
    UserSurname     NVARCHAR(50)      NOT NULL,
    UserName        NVARCHAR(50)      NOT NULL,
    UserPatronymic  NVARCHAR(60)      NULL,
    Login           NVARCHAR(100)     NOT NULL UNIQUE,
    [Password]      NVARCHAR(50)      NOT NULL
);
GO

-- ---------- Товары ----------
CREATE TABLE Product (
    ProductID       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ProductName     NVARCHAR(250)     NOT NULL,
    ProductDescription NVARCHAR(MAX)  NULL,
    ProductPhoto    NVARCHAR(255)     NULL,
    ProductPrice    DECIMAL(10,2)     NOT NULL CHECK (ProductPrice >= 0),
    CurrentDiscount TINYINT           NOT NULL DEFAULT 0
        CHECK (CurrentDiscount >= 0 AND CurrentDiscount <= 100),
    QuantityInStock INT               NOT NULL DEFAULT 0 CHECK (QuantityInStock >= 0),
    IDUnit          INT               NOT NULL REFERENCES Unit(IDUnit),
    IDCategory      INT               NOT NULL REFERENCES Category(IDCategory),
    IDSupplier      INT               NOT NULL REFERENCES Supplier(IDSupplier),
    IDManufacturer  INT               NOT NULL REFERENCES Manufacturer(IDManufacturer)
);
GO

-- ---------- Заказы и состав заказов ----------
CREATE TABLE [Order] (
    IDOrder             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderDate           DATE              NOT NULL,
    OrderDeliveryDate   DATE              NOT NULL,
    IDPickupPoint       INT               NOT NULL REFERENCES PickupPoint(IDPickupPoint),
    IDUser              INT               NULL REFERENCES [User](IDUser),
    OrderCode           INT               NOT NULL UNIQUE,
    IDStatus            INT               NOT NULL REFERENCES OrderStatus(IDStatus),
    CONSTRAINT CK_Order_Dates CHECK (OrderDeliveryDate >= OrderDate)
);
GO
CREATE TABLE OrderProduct (
    IDOrder        INT          NOT NULL REFERENCES [Order](IDOrder),
    IDProduct      INT          NOT NULL REFERENCES Product(ProductID),
    ProductCount   INT          NOT NULL CHECK (ProductCount > 0),
    CONSTRAINT PK_OrderProduct PRIMARY KEY (IDOrder, IDProduct)
);
GO

-- ============ Наполнение справочников ============
SET IDENTITY_INSERT Role ON;
INSERT INTO Role (IDRole, RoleName) VALUES (1, N'Администратор');
INSERT INTO Role (IDRole, RoleName) VALUES (2, N'Менеджер');
INSERT INTO Role (IDRole, RoleName) VALUES (3, N'Авторизированный клиент');
SET IDENTITY_INSERT Role OFF;
GO

SET IDENTITY_INSERT OrderStatus ON;
INSERT INTO OrderStatus (IDStatus, StatusName) VALUES (1, N'Завершен');
INSERT INTO OrderStatus (IDStatus, StatusName) VALUES (2, N'Новый');
SET IDENTITY_INSERT OrderStatus OFF;
GO

SET IDENTITY_INSERT Unit ON;
INSERT INTO Unit (IDUnit, UnitName) VALUES (1, N'шт.');
SET IDENTITY_INSERT Unit OFF;
GO

SET IDENTITY_INSERT Category ON;
INSERT INTO Category (IDCategory, CategoryName) VALUES (1, N'Велосипед взрослый горный');
INSERT INTO Category (IDCategory, CategoryName) VALUES (2, N'Велосипед городской взрослый');
INSERT INTO Category (IDCategory, CategoryName) VALUES (3, N'Велосипед городской подростковый');
INSERT INTO Category (IDCategory, CategoryName) VALUES (4, N'Велосипед детский горный');
INSERT INTO Category (IDCategory, CategoryName) VALUES (5, N'Велосипед детский городской');
SET IDENTITY_INSERT Category OFF;
GO

SET IDENTITY_INSERT Manufacturer ON;
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (1, N'Aero');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (2, N'Fizard');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (3, N'NEXT');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (4, N'Shimano');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (5, N'Skill bike');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (6, N'Slash');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (7, N'kari');
SET IDENTITY_INSERT Manufacturer OFF;
GO

SET IDENTITY_INSERT Supplier ON;
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (1, N'kari');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (2, N'ВелоСтрана');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (3, N'ПерспективаГрупп');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (4, N'Скилс');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (5, N'ЯндексМаркет');
SET IDENTITY_INSERT Supplier OFF;
GO

SET IDENTITY_INSERT PickupPoint ON;
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (1, N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (2, N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (3, N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (4, N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (5, N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (6, N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (7, N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (8, N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (9, N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (10, N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (11, N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (12, N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (13, N'454311, г.Лесной, ул. Новая, 19');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (14, N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (15, N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (16, N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (17, N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (18, N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (19, N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (20, N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (21, N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (22, N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (23, N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (24, N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (25, N'614164, г.Лесной,  ул. Степная, 30');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (26, N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (27, N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (28, N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (29, N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (30, N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (31, N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (32, N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (33, N'450375, г. Лесной ул. Клубная, 44');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (34, N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (35, N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO PickupPoint (IDPickupPoint, Address) VALUES (36, N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT PickupPoint OFF;
GO

-- ============ Импорт пользователей (user_import.xlsx) ============
SET IDENTITY_INSERT [User] ON;
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (1, 1, N'Никифорова', N'Весения', N'Николаевна', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (2, 1, N'Сазонов', N'Руслан', N'Германович', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (3, 1, N'Одинцов', N'Серафим', N'Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (4, 2, N'Ситдикова', N'Елена', N'Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (5, 2, N'Ворсин', N'Петр', N'Евгеньевич', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (6, 2, N'Старикова', N'Елена', N'Павловна', N'4np6se@mail.com', N'AtnDjr');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (7, 3, N'Никифорова', N'Анна', N'Семеновна', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (8, 3, N'Стелина', N'Евгения', N'Петровна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (9, 3, N'Михайлюк', N'Анна', N'Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (10, 3, N'Степанов', N'Михаил', N'Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');
SET IDENTITY_INSERT [User] OFF;
GO

-- ============ Импорт товаров (Tovar.xlsx) ============
SET IDENTITY_INSERT Product ON;
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (1, N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'Products/1.JPG', 19775, 30, 15, 1, 1, 2, 6);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (2, N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'Products/2.JPG', 19791, 30, 9, 1, 1, 2, 6);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (3, N'Велосипед городской подростковый серый', N'Городской подростковый велосипед - идеальный выбор для активного образа жизни!
Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'Products/3.JPG', 9919, 5, 12, 1, 3, 5, 4);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (4, N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'Products/4.JPG', 16442, 15, 15, 1, 2, 4, 5);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (5, N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'Products/5.JPG', 17985, 18, 50, 1, 1, 4, 5);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (6, N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'Products/6.JPG', 17621, 20, 0, 1, 1, 4, 5);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (7, N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'Products/7.JPG', 13509, 4, 5, 1, 1, 3, 3);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (8, N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'Products/8.JPG', 15212, 5, 4, 1, 4, 3, 1);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (9, N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'Products/9.JPG', 15126, 25, 3, 1, 4, 3, 2);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (10, N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', NULL, 6417, 8, 6, 1, 5, 1, 7);
SET IDENTITY_INSERT Product OFF;
GO

DBCC CHECKIDENT ('Product', RESEED, 10);
GO

-- ============ Импорт заказов (Заказ_import.xlsx) ============
-- Состав заказа («Артикул заказа»: «артикул, количество, ...») разбирается
-- в таблицу OrderProduct по номеру товара в файле импорта (1..N).
SET IDENTITY_INSERT [Order] ON;
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (1, '2023-02-27', '2023-04-20', 1, 10, 901, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (2, '2022-09-28', '2023-04-21', 11, 1, 902, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (3, '2023-03-21', '2023-04-22', 2, 2, 903, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (4, '2023-02-20', '2023-04-23', 11, 3, 904, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (5, '2023-03-17', '2023-04-24', 2, 10, 905, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (6, '2023-03-01', '2023-04-25', 15, 1, 906, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (7, '30.02.2023', '2023-04-26', 3, 2, 907, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (8, '2023-03-31', '2023-04-27', 19, 3, 908, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (9, '2023-04-02', '2023-04-28', 5, 10, 909, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (10, '2023-04-03', '2023-04-29', 19, 10, 910, 2);
SET IDENTITY_INSERT [Order] OFF;
GO

INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (1, 1, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (1, 2, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (2, 2, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (2, 1, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (3, 3, 10);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (3, 4, 10);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (4, 5, 5);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (4, 3, 4);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (5, 6, 20);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (5, 7, 20);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (6, 1, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (6, 2, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (7, 8, 3);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (7, 9, 3);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (8, 5, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (8, 6, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (9, 10, 5);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (9, 9, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (10, 9, 5);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (10, 10, 5);
GO

-- ============ Контрольные запросы ============
SELECT 'Role' AS [Table], COUNT(*) AS [Rows] FROM Role UNION ALL
SELECT 'OrderStatus', COUNT(*) FROM OrderStatus UNION ALL
SELECT 'Unit', COUNT(*) FROM Unit UNION ALL
SELECT 'Category', COUNT(*) FROM Category UNION ALL
SELECT 'Manufacturer', COUNT(*) FROM Manufacturer UNION ALL
SELECT 'Supplier', COUNT(*) FROM Supplier UNION ALL
SELECT 'PickupPoint', COUNT(*) FROM PickupPoint UNION ALL
SELECT 'User', COUNT(*) FROM [User] UNION ALL
SELECT 'Product', COUNT(*) FROM Product UNION ALL
SELECT 'Order', COUNT(*) FROM [Order] UNION ALL
SELECT 'OrderProduct', COUNT(*) FROM OrderProduct;
GO
