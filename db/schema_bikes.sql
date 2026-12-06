-- =====================================================
-- Скрипт создания базы данных "BikeShopDB"
-- Предметная область: "Продажа велосипедов"
-- СУБД: Microsoft SQL Server (T-SQL)
-- Автор: Погуляев, группа 4ИСИП-523
-- =====================================================
CREATE DATABASE BikeShopDB;
GO
USE BikeShopDB;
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

INSERT INTO Categories (CategoryName) VALUES (N'Горные велосипеды'), (N'Городские велосипеды'), (N'Детские велосипеды'), (N'Электровелосипеды');
INSERT INTO Manufacturers (ManufacturerName) VALUES (N'Stinger'), (N'Stels'), (N'Forward'), (N'Novatrack');
INSERT INTO Suppliers (SupplierName) VALUES (N'Велосипеды оптом'), (N'СпортПоставка'), (N'ДваКолеса');
INSERT INTO Units (UnitName) VALUES (N'шт.');

INSERT INTO Products (ProductArticleNumber, ProductName, CategoryID,
    ProductDescription, ManufacturerID, SupplierID, ProductPrice,
    UnitID, ProductQuantityInStock, ProductDiscount, ProductPhoto)
VALUES
    ('1001', N'Велосипед горный Stinger Element 27.5', 1, N'Алюминиевая рама, 21 скорость, дисковые тормоза', 1, 1, 32999.00, 1, 15, 5, 'bike1.jpg'),
    ('1002', N'Велосипед городской Stels Navigator 350', 2, N'Стальная рама, 7 скоростей, багажник', 2, 2, 21450.00, 1, 8, 20, 'bike2.jpg'),
    ('1003', N'Велосипед детский Novatrack Shark 20', 3, N'Рама 10 дюймов, дополнительные колёса', 4, 3, 12790.00, 1, 0, 12, 'bike3.jpg'),
    ('1004', N'Электровелосипед Forward Cyclone 2.0', 4, N'Мотор 350 Вт, запас хода 60 км', 3, 1, 79990.00, 1, 3, 0, 'bike4.jpg');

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
