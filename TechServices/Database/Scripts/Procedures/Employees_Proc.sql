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
-------------------------
CREATE OR ALTER PROC PR_Update_Employees (
    @EmployeeID UNIQUEIDENTIFIER,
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
    @IsActive   BIT,
    @Notes      NVARCHAR(500) = NULL
)
AS
    UPDATE dbo.Employees
    SET
        FirstName  = @FirstName,
        LastName   = @LastName,
        BirthDate  = @BirthDate,
        Phone      = @Phone,
        Email      = @Email,
        Address    = @Address,
        HireDate   = @HireDate,
        PositionID = @PositionID,
        GenderID   = @GenderID,
        Salary     = @Salary,
        IsActive   = @IsActive,
        Notes      = @Notes
    WHERE EmployeeID = @EmployeeID
GO
-----------------------------------------
CREATE OR ALTER PROC PR_Delete_Employees (
    @EmployeeID UNIQUEIDENTIFIER
)
AS
    DELETE FROM dbo.Employees
    WHERE EmployeeID = @EmployeeID
GO
-----------------------------------------
CREATE OR ALTER PROC PR_Show_Employees
AS
    SELECT
        EmployeeID,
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
    FROM dbo.Employees
GO
---------------------------------
CREATE OR ALTER PROC PR_Found_Employees (
    @EmployeeID UNIQUEIDENTIFIER
)
AS
    SELECT
        EmployeeID,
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
    FROM dbo.Employees
    WHERE EmployeeID = @EmployeeID
GO
---------------------------------
