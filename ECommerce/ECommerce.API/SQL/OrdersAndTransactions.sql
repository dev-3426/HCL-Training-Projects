-- Day 5: Orders, OrderItems, Payments Tables, Constraints & ACID Transaction Practice

-- 1. Orders table
IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders (
        OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        UserId INT NOT NULL,
        OrderDate DATETIME2 NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (SYSUTCDATETIME()),
        TotalAmount DECIMAL(10,2) NOT NULL,
        OrderStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Orders_OrderStatus DEFAULT ('Pending'),
        DeliveryAddress NVARCHAR(500) NOT NULL,
        CONSTRAINT CK_Orders_TotalAmount CHECK (TotalAmount >= 0),
        CONSTRAINT FK_Orders_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
END
GO

-- 2. OrderItems table
IF OBJECT_ID('dbo.OrderItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems (
        OrderItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
        OrderId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
        CONSTRAINT FK_OrderItems_Products_ProductId FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId) ON DELETE NO ACTION
    );
END
GO

-- 3. Payments table
IF OBJECT_ID('dbo.Payments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments (
        PaymentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
        OrderId INT NOT NULL,
        PaymentMethod NVARCHAR(50) NOT NULL,
        Amount DECIMAL(10,2) NOT NULL,
        PaymentStatus NVARCHAR(30) NOT NULL CONSTRAINT DF_Payments_PaymentStatus DEFAULT ('Pending'),
        PaymentDate DATETIME2 NOT NULL CONSTRAINT DF_Payments_PaymentDate DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT CK_Payments_Amount CHECK (Amount >= 0),
        CONSTRAINT UQ_Payments_OrderId UNIQUE (OrderId),
        CONSTRAINT FK_Payments_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE
    );
END
GO

-- 4. Practice ACID Transaction: Order placement with COMMIT / ROLLBACK
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @UserId INT = 2;
    DECLARE @ProductId INT = 1;
    DECLARE @Qty INT = 1;
    DECLARE @UnitPrice DECIMAL(10,2);
    DECLARE @Stock INT;

    SELECT @UnitPrice = Price, @Stock = StockQuantity
    FROM dbo.Products
    WHERE ProductId = @ProductId AND IsActive = 1;

    IF @UnitPrice IS NULL OR @Stock < @Qty
        THROW 50001, 'Product unavailable or insufficient stock.', 1;

    INSERT INTO dbo.Orders (UserId, OrderDate, TotalAmount, OrderStatus, DeliveryAddress)
    VALUES (@UserId, SYSUTCDATETIME(), @UnitPrice * @Qty, 'Confirmed', N'123 Main Street, Chennai - 600001');

    DECLARE @NewOrderId INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    VALUES (@NewOrderId, @ProductId, @Qty, @UnitPrice);

    UPDATE dbo.Products
    SET StockQuantity = StockQuantity - @Qty
    WHERE ProductId = @ProductId;

    INSERT INTO dbo.Payments (OrderId, PaymentMethod, Amount, PaymentStatus, PaymentDate)
    VALUES (@NewOrderId, 'Card', @UnitPrice * @Qty, 'Completed', SYSUTCDATETIME());

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
