CREATE OR ALTER PROC PR_Insert_Employees (
    @FirstName  NVARCHAR(50),
    @LastName   NVARCHAR(50),
    @BirthDate  DATE = NULL,
    @Phone      NVARCHAR(20) = NULL,
    @Email      NVARCHAR(100) = NULL,
    @Address    NVARCHAR(250) = NULL,
    @HireDate   DATE,
    @PositionID UNIQUEIDENTIFIER,
    @GenderID   UNIQUEIDENTIFIER,
    @Salary     DECIMAL(12,2),
    @IsActive   BIT = 1,
    @Notes      NVARCHAR(500) = NULL
)
AS
    INSERT INTO dbo.Employees (
        FirstName,
        LastName,
        BirthDate,
        Phone,
        Email,
        Address,
        HireDate,
        PositionID,
        GenderID,
        Salary,
        IsActive,
        Notes
    )
    VALUES (
        @FirstName,
        @LastName,
        @BirthDate,
        @Phone,
        @Email,
        @Address,
        @HireDate,
        @PositionID,
        @GenderID,
        @Salary,
        @IsActive,
        @Notes
    )
GO
-------------------------------------------------
CREATE OR ALTER PROC PR_Insert_Positions (
    @PositionName NVARCHAR(100),
    @Description  NVARCHAR(300) = NULL,
    @IsActive     BIT = 1
)
AS
    INSERT INTO dbo.Positions (
        PositionName,
        Description,
        IsActive
    )
    VALUES (
        @PositionName,
        @Description,
        @IsActive
    )
GO
-------------------------------------------------
CREATE OR ALTER PROC PR_Insert_Users (
    @EmployeeID   UNIQUEIDENTIFIER,
    @Username     NVARCHAR(50),
    @PasswordHash NVARCHAR(255),
    @LastLoginAt  DATETIME2 = NULL,
    @IsActive     BIT = 1
)
AS
    INSERT INTO dbo.Users (
        EmployeeID,
        Username,
        PasswordHash,
        LastLoginAt,
        IsActive
    )
    VALUES (
        @EmployeeID,
        @Username,
        @PasswordHash,
        @LastLoginAt,
        @IsActive
    )
GO
-------------------------------------------------
CREATE OR ALTER PROC PR_Insert_Roles (
    @RoleName    NVARCHAR(50),
    @Description NVARCHAR(250) = NULL,
    @IsActive    BIT = 1
)
AS
    INSERT INTO dbo.Roles (
        RoleName,
        Description,
        IsActive
    )
    VALUES (
        @RoleName,
        @Description,
        @IsActive
    )
GO
-------------------------------------------------
