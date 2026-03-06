-- =========================================
-- Products Database
-- =========================================
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Products')
BEGIN
    CREATE DATABASE Products;
END
GO

USE Products;
GO

IF OBJECT_ID('Products', 'U') IS NULL
BEGIN
CREATE TABLE Products (
    ProductID uniqueidentifier  NOT NULL PRIMARY KEY,
    ProductName NVARCHAR(50) NOT NULL,
    Category NVARCHAR(50) NULL,
    UnitPrice float NULL,
    QuantityInStock INT NULL
);
END
GO

INSERT INTO Products (ProductID, ProductName, Category, UnitPrice, QuantityInStock) VALUES
('1a9df78b-3f46-4c3d-9f2a-1b9f69292a77', 'Apple iPhone 15 Pro Max', 'Electronics', 1299.99, 50),
('2c8e8e7c-97a3-4b11-9a1b-4dbe681cfe17', 'Samsung Foldable Smart Phone 2', 'Electronics', 1499.99, 100),
('3f3e8b3a-4a50-4cd0-8d8e-1e178ae2cfc1', 'Ergonomic Office Chair', 'Furniture', 249.99, 25),
('4c9b6f71-6c5d-485f-8db2-58011a236b63', 'Coffee Table with Storage', 'Furniture', 179.99, 30),
('5d7e36bf-65c3-4a71-bf97-740d561d8b65', 'Samsung QLED 75 inch', 'Electronics', 1999.99, 20),
('6a14f510-72c1-42c8-9a5a-8ef8f3f45a0d', 'Running Shoes', 'Furniture', 49.99, 75),
('7b39ef14-932b-4c84-9187-55b748d2b28f', 'Anti-Theft Laptop Backpack', 'Accessories', 59.99, 60),
('8c5f6e73-68fc-49d9-99b4-aecc3706a4f4', 'LG OLED 65 inch', 'Electronics', 1499.99, 15),
('9e7e7085-6f4e-4921-8f15-c59f084080f9', 'Modern Dining Table', 'Furniture', 699.99, 10),
('10d7b110-ecdb-4921-85a4-58a5d1b32bf4', 'PlayStation 5', 'Electronics', 499.99, 40),
('11f2e86a-9d5d-42f9-b3c2-3e4d652e3df8', 'Executive Office Desk', 'Furniture', 299.99, 18),
('12b369b7-9101-41b1-a653-6c6c9a4fe1e4', 'Breville Smart Blender', 'HomeAppliances', 129.99, 50);
GO

-- =========================================
-- Users Database
-- =========================================
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Users')
BEGIN
    CREATE DATABASE Users;
END
GO

USE Users;
GO

IF OBJECT_ID('Users', 'U') IS NULL
BEGIN
CREATE TABLE Users (
    UserID uniqueidentifier  NOT NULL PRIMARY KEY,
    Email NVARCHAR(50) NOT NULL,
    PersonName NVARCHAR(50) NULL,
    Gender NVARCHAR(50) NULL,
    Password NVARCHAR(50) NULL
);
END
GO

INSERT INTO Users (UserID, Email, PersonName, Gender, Password) VALUES
('DF43EBAA-3540-4CBE-9BC7-014BF3CB4F56', 'testuser@gmail.com', 'testuser', 'Male', 'test@123'),
('CF6AAA6D-576C-4693-8AC2-96E65323670B', 'test2@example.com', 'test2', 'Male', 'test2'),
('9627A274-EA07-4D3B-AFF0-E695E4F12A02', 'test1@example.com', 'test1', 'Male', 'test1');
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Orders')
BEGIN
    CREATE DATABASE Orders;
END
GO

USE Orders;
GO

GO
CREATE TABLE Orders (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    OrderID UNIQUEIDENTIFIER NOT NULL,
    UserID UNIQUEIDENTIFIER NOT NULL,
    OrderDate DATETIME2 NOT NULL,
    TotalBill DECIMAL(18,2) NOT NULL
);
GO
GO
CREATE TABLE OrderItem (
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    OrderID UNIQUEIDENTIFIER NOT NULL,
    ProductID UNIQUEIDENTIFIER NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    Quantity INT NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItem_Orders
        FOREIGN KEY (OrderID) REFERENCES Orders(Id)
);
GO

GO
INSERT INTO Orders (Id, OrderID, UserID, OrderDate, TotalBill) VALUES
('4d9b6010-48e6-4a0e-bd4e-461c85c32c1d','4d9b6010-48e6-4a0e-bd4e-461c85c32c1d','CF6AAA6D-576C-4693-8AC2-96E65323670B','2050-10-20T08:00:00',2799.98),
('62c2fb9c-b36e-497e-b0b7-f07c6c3c22b2','62c2fb9c-b36e-497e-b0b7-f07c6c3c22b2','8ff22c7d-18c7-4ef0-a0ac-988ecb2ac7f5','2050-10-21T09:00:00',969.95),
('e3f6d6b7-bc84-48e3-8d22-961e1e084f0e','e3f6d6b7-bc84-48e3-8d22-961e1e084f0e','8ff22c7d-18c7-4ef0-a0ac-988ecb2ac7f5','2050-10-22T10:00:00',5499.88),
('af168b29-b6c5-45ed-a4f1-19c04f368d1a','af168b29-b6c5-45ed-a4f1-19c04f368d1a','9627A274-EA07-4D3B-AFF0-E695E4F12A02','2050-10-23T11:00:00',5039.94),
('3a0e5c1a-446e-4e0c-90dc-b87e0576cf36','3a0e5c1a-446e-4e0c-90dc-b87e0576cf36','9627A274-EA07-4D3B-AFF0-E695E4F12A02','2050-10-24T12:00:00',6679.94),
('a07e908e-57b1-49f0-b18e-4860b0948cf2','a07e908e-57b1-49f0-b18e-4860b0948cf2','9627A274-EA07-4D3B-AFF0-E695E4F12A02','2050-10-25T13:00:00',859.96),
('b8f3fbfc-5648-40f8-bb51-f158b32f77d9','b8f3fbfc-5648-40f8-bb51-f158b32f77d9','c32f8b42-60e6-4c02-90a7-9143ab37189f','2050-10-26T14:00:00',2849.97),
('c6a05e2e-81c0-4a43-80d1-8fd6936318e2','c6a05e2e-81c0-4a43-80d1-8fd6936318e2','CF6AAA6D-576C-4693-8AC2-96E65323670B','2050-10-27T15:00:00',9499.94),
('d66c9b87-0f4b-482d-b87b-fc5b96b59871','d66c9b87-0f4b-482d-b87b-fc5b96b59871','CF6AAA6D-576C-4693-8AC2-96E65323670B','2050-10-28T16:00:00',2999.98),
('e2a3ff6b-ba0e-463e-bc07-aa4421317a53','e2a3ff6b-ba0e-463e-bc07-aa4421317a53','CF6AAA6D-576C-4693-8AC2-96E65323670B','2024-03-01T17:00:00',9679.26);

INSERT INTO OrderItem (Id, OrderID, ProductID, UnitPrice, Quantity, TotalPrice) VALUES
(NEWID(),'4d9b6010-48e6-4a0e-bd4e-461c85c32c1d','1a9df78b-3f46-4c3d-9f2a-1b9f69292a77',1299.99,1,1299.99),
(NEWID(),'4d9b6010-48e6-4a0e-bd4e-461c85c32c1d','2c8e8e7c-97a3-4b11-9a1b-4dbe681cfe17',1499.99,1,1499.99),

(NEWID(),'62c2fb9c-b36e-497e-b0b7-f07c6c3c22b2','3f3e8b3a-4a50-4cd0-8d8e-1e178ae2cfc1',249.99,1,249.99),
(NEWID(),'62c2fb9c-b36e-497e-b0b7-f07c6c3c22b2','4c9b6f71-6c5d-485f-8db2-58011a236b63',179.99,4,719.96),

(NEWID(),'e3f6d6b7-bc84-48e3-8d22-961e1e084f0e','3f3e8b3a-4a50-4cd0-8d8e-1e178ae2cfc1',249.99,10,2499.90),
(NEWID(),'e3f6d6b7-bc84-48e3-8d22-961e1e084f0e','2c8e8e7c-97a3-4b11-9a1b-4dbe681cfe17',1499.99,2,2999.98);
GO