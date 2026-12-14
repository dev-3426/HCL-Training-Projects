-- Day 4: Cart, CartItems, Product Indexes & Practice Search/Filter/Sort/Pagination/JOIN Queries

-- 1. Carts and CartItems tables (with PKs, FKs, and relationships)
IF OBJECT_ID('dbo.Carts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Carts (
        CartId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Carts PRIMARY KEY,
        UserId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Carts_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_Carts_UpdatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Carts_UserId UNIQUE (UserId),
        CONSTRAINT FK_Carts_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID('dbo.CartItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CartItems (
        CartItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CartItems PRIMARY KEY,
        CartId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL CONSTRAINT DF_CartItems_Quantity DEFAULT (1),
        CONSTRAINT CK_CartItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT UQ_CartItems_CartId_ProductId UNIQUE (CartId, ProductId),
        CONSTRAINT FK_CartItems_Carts_CartId FOREIGN KEY (CartId) REFERENCES dbo.Carts(CartId) ON DELETE CASCADE,
        CONSTRAINT FK_CartItems_Products_ProductId FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId) ON DELETE CASCADE
    );
END
GO

-- 2. Indexes on frequently searched product fields
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_ProductName' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE INDEX IX_Products_ProductName ON dbo.Products (ProductName);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_Price' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE INDEX IX_Products_Price ON dbo.Products (Price);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_CategoryId_IsActive' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE INDEX IX_Products_CategoryId_IsActive ON dbo.Products (CategoryId, IsActive);
GO

-- 3. Practice product search, filtering, sorting, pagination, and JOIN queries
DECLARE @Keyword NVARCHAR(100) = N'Laptop';
DECLARE @CategoryId INT = NULL;
DECLARE @MinPrice DECIMAL(10,2) = 100.00;
DECLARE @MaxPrice DECIMAL(10,2) = 100000.00;
DECLARE @Page INT = 1;
DECLARE @PageSize INT = 10;

SELECT
    p.ProductId,
    p.ProductName,
    p.Description,
    p.Price,
    p.StockQuantity,
    p.IsActive,
    c.CategoryId,
    c.CategoryName
FROM dbo.Products p
INNER JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
WHERE
    (@Keyword IS NULL OR p.ProductName LIKE N'%' + @Keyword + N'%' OR p.Description LIKE N'%' + @Keyword + N'%')
    AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
    AND (@MinPrice IS NULL OR p.Price >= @MinPrice)
    AND (@MaxPrice IS NULL OR p.Price <= @MaxPrice)
ORDER BY p.Price ASC, p.ProductName ASC
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY;
GO

-- 4. Practice Cart JOIN query with item subtotals
SELECT
    u.UserId,
    u.Name AS CustomerName,
    ct.CartId,
    ci.CartItemId,
    p.ProductId,
    p.ProductName,
    p.Price AS UnitPrice,
    ci.Quantity,
    (p.Price * ci.Quantity) AS Subtotal
FROM dbo.Carts ct
INNER JOIN dbo.Users u ON ct.UserId = u.UserId
INNER JOIN dbo.CartItems ci ON ct.CartId = ci.CartId
INNER JOIN dbo.Products p ON ci.ProductId = p.ProductId;
GO
