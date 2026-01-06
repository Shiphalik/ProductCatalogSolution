-- ===============================
-- Database Creation
-- ===============================

CREATE DATABASE  ProductCatalog
GO
USE ProductCatalog
GO

-- ===============================
-- Table Creation
-- ===============================

CREATE TABLE Categories(
     CategoryId INT IDENTITY(1,1) PRIMARY KEY,
     CategoryName VARCHAR(100) NOT NULL, 
     Description VARCHAR(250)
)
GO

CREATE TABLE Products(
     ProductId INT IDENTITY(1,1) PRIMARY KEY,
     ProductName VARCHAR(100) NOT NULL,
     Description VARCHAR(250),
     Quantity INT, 
     Price DECIMAL(10,2)
)
GO

CREATE TABLE ProductCategories(
     ProductId INT NOT NULL,
     CategoryId INT NOT NULL,
     FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
     FOREIGN KEY(CategoryId) REFERENCES Categories(CategoryId)
)
GO

-- ===============================
-- Sample Data (Recommended)
-- ===============================

INSERT INTO Categories VALUES ('Electronics','Electronic Items')
INSERT INTO Categories VALUES ('Footwear','Shoes Items')
GO

INSERT INTO Products VALUES ('Laptop','Dell Laptop',10,65000)
INSERT INTO Products VALUES ('Shoes','Running Shoes',25,3500)
GO

INSERT INTO ProductCategories VALUES (1,1)
INSERT INTO ProductCategories VALUES (2,2)
GO

-- ===============================
-- Stored Procedures
-- ===============================
              --Add Products 
CREATE PROCEDURE sp_AddProduct
(
  @ProductName VARCHAR(100),
  @Description VARCHAR(250),
  @Quantity INT,
  @Price DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO Products(ProductName, Description, Quantity, Price) 
    VALUES (@ProductName, @Description, @Quantity, @Price)
END
GO

          -- Update Products
CREATE PROCEDURE sp_UpdateProduct
(
   @ProductId INT,
   @ProductName VARCHAR(100),
   @Description VARCHAR(250),
   @Quantity INT,
   @Price DECIMAL(10,2)
)
AS 
BEGIN
    IF EXISTS(SELECT 1 FROM Products WHERE ProductId = @ProductId)
    BEGIN
        UPDATE Products SET 
             ProductName = @ProductName, 
             Description = @Description,
             Quantity = @Quantity,
             Price = @Price
        WHERE ProductId = @ProductId
    END
END
GO

         -- Delete Products
CREATE PROCEDURE sp_DeleteProduct
(
  @ProductId INT
)
AS
BEGIN
    IF EXISTS(SELECT 1 FROM Products WHERE ProductId = @ProductId)
    BEGIN
        DELETE FROM Products WHERE ProductId = @ProductId
    END
END
GO

          --Add Category
CREATE PROCEDURE sp_AddCategory
(
   @CategoryName VARCHAR(100),
   @Description VARCHAR(250)
)
AS
BEGIN
    INSERT INTO Categories(CategoryName, Description)
    VALUES (@CategoryName, @Description)
END
GO

         --Update Category
CREATE PROCEDURE sp_UpdateCategory
(
   @CategoryId INT,
   @CategoryName VARCHAR(100),
   @Description VARCHAR(250)
)
AS
BEGIN
    IF EXISTS(SELECT 1 FROM Categories WHERE CategoryId = @CategoryId)
    BEGIN
        UPDATE Categories SET
             CategoryName = @CategoryName,
             Description = @Description
        WHERE CategoryId = @CategoryId
    END
END
GO

         --Delete Category
CREATE PROCEDURE sp_DeleteProcedure
(
   @CategoryId INT
)
AS
BEGIN
    IF EXISTS(SELECT 1 FROM Categories WHERE CategoryId = @CategoryId)
    BEGIN
        DELETE FROM Categories WHERE CategoryId = @CategoryId
    END
END
GO