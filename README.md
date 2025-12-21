-- 1. Crear base de datos
CREATE DATABASE ProductDB;
GO

USE ProductDB;
GO

-- 2. Crear tabla Products
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Price DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO

-- 3. Insertar datos de prueba
INSERT INTO Products (Name, Description, Price, Stock) VALUES
('Laptop', 'High performance laptop', 999.99, 50),
('Mouse', 'Wireless mouse', 29.99, 150),
('Keyboard', 'Mechanical keyboard', 89.99, 75),
('Monitor', '27-inch 4K monitor', 349.99, 30);
GO


curl -X POST https://localhost:7245/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Tablet",
    "description": "10-inch tablet",
    "price": 299.99,
    "stock": 40
  }'


  curl https://localhost:7245/api/products


  ### librerias para pruebas unitarias
>- dotnet add package xunit
>- dotnet add package xunit.runner.visualstudio
>- dotnet add package Moq
>- dotnet add package Microsoft.NET.Test.Sdk
>- dotnet add package Microsoft.AspNetCore.Mvc.Core
>- dotnet remove package NUnit
>- dotnet remove package NUnit3TestAdapter



