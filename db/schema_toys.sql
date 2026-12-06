-- =====================================================
-- Скрипт создания базы данных "ToyShopDB"
-- Предметная область: "Продажа игрушек"
-- СУБД: Microsoft SQL Server (T-SQL)
-- Автор: Погуляев, группа 4ИСИП-123
-- =====================================================
CREATE DATABASE ToyShopDB;
GO
USE ToyShopDB;
GO

CREATE TABLE Roles (
    RoleID   INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL
);

CREATE TABLE Users (
    UserID         INT IDENTITY(1,1) PRIMARY KEY,
    UserSurname    NVARCHAR(50)  NOT NULL,
    UserName       NVARCHAR(50)  NOT NULL,
    UserPatronymic NVARCHAR(50)  NULL,
    UserLogin      NVARCHAR(50)  NOT NULL UNIQUE,
    UserPassword   NVARCHAR(50)  NOT NULL,
    RoleID         INT NOT NULL REFERENCES Roles(RoleID)
);

CREATE TABLE Categories (
    CategoryID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);

CREATE TABLE Manufacturers (
    ManufacturerID   INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL
);

CREATE TABLE Suppliers (
    SupplierID   INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL
);

CREATE TABLE Units (
    UnitID   INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL
);

CREATE TABLE Products (
    ProductID              INT IDENTITY(1,1) PRIMARY KEY,
    ProductArticleNumber   NVARCHAR(20)   NOT NULL UNIQUE,
    ProductName            NVARCHAR(200)  NOT NULL,
    CategoryID             INT NOT NULL REFERENCES Categories(CategoryID),
    ProductDescription     NVARCHAR(1000) NULL,
    ManufacturerID         INT NOT NULL REFERENCES Manufacturers(ManufacturerID),
    SupplierID             INT NOT NULL REFERENCES Suppliers(SupplierID),
    ProductPrice           DECIMAL(10,2)  NOT NULL CHECK (ProductPrice >= 0),
    UnitID                 INT NOT NULL REFERENCES Units(UnitID),
    ProductQuantityInStock INT NOT NULL CHECK (ProductQuantityInStock >= 0),
    ProductDiscount        INT NOT NULL DEFAULT 0
                           CHECK (ProductDiscount BETWEEN 0 AND 100),
    ProductPhoto           NVARCHAR(200)  NULL
);

CREATE TABLE OrderStatuses (
    StatusID   INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL
);

CREATE TABLE PickupPoints (
    PickupPointID INT IDENTITY(1,1) PRIMARY KEY,
    PickupAddress NVARCHAR(200) NOT NULL
);

CREATE TABLE Orders (
    OrderID       INT IDENTITY(1,1) PRIMARY KEY,
    StatusID      INT NOT NULL REFERENCES OrderStatuses(StatusID),
    PickupPointID INT NOT NULL REFERENCES PickupPoints(PickupPointID),
    ClientID      INT NULL REFERENCES Users(UserID),
    OrderDate     DATE NOT NULL,
    DeliveryDate  DATE NULL
);

CREATE TABLE OrderProduct (
    OrderProductID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID   INT NOT NULL REFERENCES Orders(OrderID),
    ProductID INT NOT NULL REFERENCES Products(ProductID),
    Quantity  INT NOT NULL CHECK (Quantity > 0)
);
GO

INSERT INTO Roles (RoleName) VALUES
    (N'Клиент'), (N'Менеджер'), (N'Администратор');

INSERT INTO Users (UserSurname, UserName, UserPatronymic,
                   UserLogin, UserPassword, RoleID)
VALUES
    (N'Иванова',  N'Мария',   N'Игоревна',   'client1', '12345',  1),
    (N'Петров',   N'Алексей', N'Сергеевич',  'manager1','manager',2),
    (N'Сидорова', N'Елена',   N'Викторовна', 'admin1',  'admin',  3);

INSERT INTO Categories (CategoryName) VALUES (N'Конструкторы'), (N'Куклы'), (N'Машинки'), (N'Настольные игры');
INSERT INTO Manufacturers (ManufacturerName) VALUES (N'LEGO'), (N'Mattel'), (N'Hasbro'), (N'Simba');
INSERT INTO Suppliers (SupplierName) VALUES (N'Мир игрушек'), (N'Детский опт'), (N'Играй-ка');
INSERT INTO Units (UnitName) VALUES (N'шт.');

INSERT INTO Products (ProductArticleNumber, ProductName, CategoryID,
    ProductDescription, ManufacturerID, SupplierID, ProductPrice,
    UnitID, ProductQuantityInStock, ProductDiscount, ProductPhoto)
VALUES
    ('2001', N'Конструктор LEGO Classic 11015', 1, N'750 деталей, для детей от 4 лет', 1, 1, 4599.00, 1, 10, 25, 'toy1.jpg'),
    ('2002', N'Кукла Barbie Модница', 2, N'Кукла 29 см с аксессуарами', 2, 2, 2199.00, 1, 30, 0, 'toy2.jpg'),
    ('2003', N'Машинка Hot Wheels базовая', 3, N'Металлическая модель масштаба 1:64', 2, 3, 349.00, 1, 150, 10, 'toy3.jpg'),
    ('2004', N'Настольная игра Hasbro Монополия', 4, N'Классическая экономическая игра', 3, 1, 2899.00, 1, 0, 5, 'toy4.jpg');

INSERT INTO OrderStatuses (StatusName) VALUES
    (N'Новый'), (N'В обработке'), (N'В пути'), (N'Завершён');

INSERT INTO PickupPoints (PickupAddress) VALUES
    (N'г. Москва, ул. Ленина, д. 1'),
    (N'г. Москва, пр. Мира, д. 25'),
    (N'г. Москва, ул. Садовая, д. 14');

INSERT INTO Orders (StatusID, PickupPointID, ClientID,
                    OrderDate, DeliveryDate)
VALUES
    (1, 1, 1, '2026-11-20', '2026-11-27'),
    (4, 2, 1, '2026-10-05', '2026-10-09');

INSERT INTO OrderProduct (OrderID, ProductID, Quantity) VALUES
    (1, 1, 1), (1, 3, 2), (2, 2, 1);
GO
