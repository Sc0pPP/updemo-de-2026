-- ==============================================================
-- Скрипт создания базы данных MirIgrushekDB
-- ООО «МирИгрушек» — магазин по продаже игрушек (Вариант 4)
-- СУБД: Microsoft SQL Server. Структура соответствует 3НФ,
-- ссылочная целостность обеспечена первичными и внешними ключами.
-- ==============================================================
USE master;
GO
IF DB_ID(N'MirIgrushekDB') IS NOT NULL
BEGIN
    -- Принудительно завершаем чужие подключения, чтобы удаление не блокировалось
    ALTER DATABASE MirIgrushekDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MirIgrushekDB;
END
GO
CREATE DATABASE MirIgrushekDB;
GO
USE MirIgrushekDB;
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
INSERT INTO Category (IDCategory, CategoryName) VALUES (1, N'Детский музыкальный инструмент');
INSERT INTO Category (IDCategory, CategoryName) VALUES (2, N'Игровой набор');
INSERT INTO Category (IDCategory, CategoryName) VALUES (3, N'Конструктор');
INSERT INTO Category (IDCategory, CategoryName) VALUES (4, N'Машинка');
SET IDENTITY_INSERT Category OFF;
GO

SET IDENTITY_INSERT Manufacturer ON;
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (1, N'ABSпластик');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (2, N'BambiniFelici');
INSERT INTO Manufacturer (IDManufacturer, ManufacturerName) VALUES (3, N'Junion');
SET IDENTITY_INSERT Manufacturer OFF;
GO

SET IDENTITY_INSERT Supplier ON;
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (1, N'CHILITOY');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (2, N'Knauf');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (3, N'Pikeshop');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (4, N'Playbig');
INSERT INTO Supplier (IDSupplier, SupplierName) VALUES (5, N'Vinylon');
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
VALUES (1, 1, N'Ворсин', N'Петр', N'Евгеньевич', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (2, 1, N'Старикова', N'Елена', N'Павловна', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (3, 1, N'Одинцов', N'Серафим', N'Артёмович', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (4, 2, N'Михайлюк', N'Анна', N'Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (5, 2, N'Ситдикова', N'Елена', N'Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (6, 2, N'Никифорова', N'Весения', N'Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (7, 3, N'Степанов', N'Михаил', N'Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (8, 3, N'Ворсин', N'Петр', N'Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (9, 3, N'Старикова', N'Елена', N'Павловна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO [User] (IDUser, IDRole, UserSurname, UserName, UserPatronymic, Login, [Password])
VALUES (10, 3, N'Сазонов', N'Руслан', N'Германович', N'4np6se@mail.com', N'AtnDjr');
SET IDENTITY_INSERT [User] OFF;
GO

-- ============ Импорт товаров (Tovar.xlsx) ============
SET IDENTITY_INSERT Product ON;
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (1, N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей.', N'Products/1.JPG', 1414, 22, 50, 1, 2, 3, 1);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (2, N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', N'Products/2.JPG', 771, 15, 26, 1, 3, 4, 1);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (3, N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', N'Products/3.JPG', 2750, 15, 0, 1, 1, 4, 2);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (4, N'Машинка игрушка диско шар светящаяся музыкальная', N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', N'Products/4.JPG', 368, 6, 7, 1, 4, 2, 1);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (5, N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', N'Products/5.JPG', 3426, 10, 21, 1, 2, 2, 2);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (6, N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'Products/6.JPG', 7400, 15, 0, 1, 2, 2, 3);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (7, N'Синтезатор детский с микрофоном 61 клавиша', N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', N'Products/7.JPG', 1749, 10, 35, 1, 1, 1, 3);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (8, N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', N'Products/8.JPG', 1624, 9, 20, 1, 2, 5, 3);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (9, N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'Products/9.JPG', 305, 9, 31, 1, 1, 5, 2);
INSERT INTO Product (ProductID, ProductName, ProductDescription, ProductPhoto,
                     ProductPrice, CurrentDiscount, QuantityInStock,
                     IDUnit, IDCategory, IDSupplier, IDManufacturer)
VALUES (10, N'Большой набор опытов и экспериментов для детей 14 в 1', N'Большой набор опытов и экспериментов для детей 14 в 1', N'Products/10.JPG', 2506, 8, 27, 1, 2, 5, 2);
SET IDENTITY_INSERT Product OFF;
GO

DBCC CHECKIDENT ('Product', RESEED, 10);
GO

-- ============ Импорт заказов (Заказ_import.xlsx) ============
-- Состав заказа («Артикул заказа»: «артикул, количество, ...») разбирается
-- в таблицу OrderProduct по номеру товара в файле импорта (1..N).
SET IDENTITY_INSERT [Order] ON;
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (1, '2025-02-27', '2025-04-20', 1, 7, 901, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (2, '2024-09-28', '2025-04-21', 11, 8, 902, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (3, '2025-03-21', '2025-04-22', 2, 9, 903, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (4, '2025-02-20', '2025-04-23', 11, 10, 904, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (5, '2025-03-17', '2025-04-24', 2, 7, 905, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (6, '2025-03-01', '2025-04-25', 15, 8, 906, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (7, '30.02.2025', '2025-04-26', 3, 9, 907, 1);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (8, '2025-03-31', '2025-04-27', 19, 10, 908, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (9, '2025-04-02', '2025-04-28', 5, 9, 909, 2);
INSERT INTO [Order] (IDOrder, OrderDate, OrderDeliveryDate, IDPickupPoint, IDUser, OrderCode, IDStatus)
VALUES (10, '2025-04-03', '2025-04-29', 19, 10, 910, 2);
SET IDENTITY_INSERT [Order] OFF;
GO

INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (1, 1, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (1, 2, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (2, 3, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (2, 4, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (3, 5, 10);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (3, 6, 10);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (4, 7, 5);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (4, 8, 4);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (5, 9, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (5, 10, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (6, 1, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (6, 2, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (7, 3, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (7, 4, 1);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (8, 5, 10);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (8, 6, 10);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (9, 7, 5);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (9, 8, 4);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (10, 9, 2);
INSERT INTO OrderProduct (IDOrder, IDProduct, ProductCount) VALUES (10, 10, 2);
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
