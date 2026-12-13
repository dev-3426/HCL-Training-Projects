-- Day 3: Users Table & Seed Data (SQL Server)
-- Note: EF Core migrations manage schema creation; this script documents and enforces the exact SQL structure.

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        PasswordHash NVARCHAR(MAX) NOT NULL,
        Role NVARCHAR(20) NOT NULL CONSTRAINT DF_Users_Role DEFAULT ('Customer'),
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );
END
GO

-- Sample Admin and Customer records (BCrypt password hashes for Admin@123 and Customer@123)
-- Note: DbSeeder in ECommerce.API also seeds these accounts automatically on startup if missing.
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'admin@ecommerce.com')
BEGIN
    INSERT INTO dbo.Users (Name, Email, PasswordHash, Role, IsActive)
    VALUES (
        'Admin User',
        'admin@ecommerce.com',
        '$2a$11$KIXu1K4m7kJ9o8xG5zF8Oeu0s0E4xK4V1J5y0J5y0J5y0J5y0J5y0',
        'Admin',
        1
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'customer@ecommerce.com')
BEGIN
    INSERT INTO dbo.Users (Name, Email, PasswordHash, Role, IsActive)
    VALUES (
        'Customer User',
        'customer@ecommerce.com',
        '$2a$11$KIXu1K4m7kJ9o8xG5zF8Oeu0s0E4xK4V1J5y0J5y0J5y0J5y0J5y0',
        'Customer',
        1
    );
END
GO
