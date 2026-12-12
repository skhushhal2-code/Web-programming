CREATE DATABASE AdoNetServiceDb;
GO
USE AdoNetServiceDb;
GO
CREATE TABLE dbo.Products(ProductId INT IDENTITY PRIMARY KEY,Name NVARCHAR(120) NOT NULL,Price DECIMAL(18,2) NOT NULL CHECK(Price>0),StockQuantity INT NOT NULL CHECK(StockQuantity>=0));
CREATE TABLE dbo.Orders(OrderId INT IDENTITY PRIMARY KEY,CreatedUtc DATETIME2 NOT NULL);
CREATE TABLE dbo.OrderItems(OrderItemId INT IDENTITY PRIMARY KEY,OrderId INT NOT NULL REFERENCES dbo.Orders(OrderId),ProductId INT NOT NULL REFERENCES dbo.Products(ProductId),Quantity INT NOT NULL CHECK(Quantity>0),UnitPrice DECIMAL(18,2) NOT NULL);
INSERT dbo.Products(Name,Price,StockQuantity) VALUES(N'Wireless Mouse',599,50),(N'USB-C Cable',249,100),(N'Laptop Stand',1299,20);