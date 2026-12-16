CREATE DATABASE Week4Lab;
USE Week4Lab;
GO
IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Priority INT NOT NULL CHECK (Priority BETWEEN 1 AND 4)
);
GO
SELECT * FROM dbo.Customers;