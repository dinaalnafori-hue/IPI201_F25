--------------------------------------------------------------------

CREATE TABLE Genders
(
    GenderID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    GenderName NVARCHAR(20) NOT NULL UNIQUE
);
GO
--------------------------------------------------------------------

CREATE TABLE Positions
(
    PositionID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    PositionName NVARCHAR(100) NOT NULL UNIQUE,

    Description NVARCHAR(300),

    IsActive BIT NOT NULL DEFAULT 1
);
GO
--------------------------------------------------------------------
CREATE TABLE Employees
(
    EmployeeID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,

    BirthDate DATE,

    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(250),

    HireDate DATE NOT NULL,

    PositionID UNIQUEIDENTIFIER NOT NULL,
    GenderID UNIQUEIDENTIFIER NOT NULL,

    Salary DECIMAL(12,2) NOT NULL,

    IsActive BIT NOT NULL DEFAULT 1,

    Notes NVARCHAR(500),

    CONSTRAINT FK_Employees_Positions
        FOREIGN KEY (PositionID)
        REFERENCES Positions(PositionID),

    CONSTRAINT FK_Employees_Genders
        FOREIGN KEY (GenderID)
        REFERENCES Genders(GenderID)
);
GO
--------------------------------------------------------------------

CREATE TABLE Users
(
    UserID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    EmployeeID UNIQUEIDENTIFIER NOT NULL,

    Username NVARCHAR(50) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,

    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    LastLoginAt DATETIME2,

    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT FK_Users_Employees
        FOREIGN KEY (EmployeeID)
        REFERENCES Employees(EmployeeID),

    CONSTRAINT UQ_Users_EmployeeID
        UNIQUE (EmployeeID),

    CONSTRAINT UQ_Users_Username
        UNIQUE (Username)
);
GO
--------------------------------------------------------------------

CREATE TABLE Roles
(
    RoleID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    RoleName NVARCHAR(50) NOT NULL UNIQUE,

    Description NVARCHAR(250),

    IsActive BIT NOT NULL DEFAULT 1
);
GO
--------------------------------------------------------------------

CREATE TABLE UserRoles
(
    UserRoleID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    UserID UNIQUEIDENTIFIER NOT NULL,
    RoleID UNIQUEIDENTIFIER NOT NULL,

    AssignedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    AssignedBy UNIQUEIDENTIFIER,

    CONSTRAINT FK_UserRoles_Users
        FOREIGN KEY (UserID)
        REFERENCES Users(UserID),

    CONSTRAINT FK_UserRoles_Roles
        FOREIGN KEY (RoleID)
        REFERENCES Roles(RoleID),

    CONSTRAINT FK_UserRoles_AssignedBy
        FOREIGN KEY (AssignedBy)
        REFERENCES Users(UserID),

    CONSTRAINT UQ_UserRoles_User_Role
        UNIQUE (UserID, RoleID)
);
GO
--------------------------------------------------------------------

CREATE TABLE Customers
(
    CustomerID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,

    GenderID UNIQUEIDENTIFIER NOT NULL,

    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(250),

    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    IsActive BIT NOT NULL DEFAULT 1,

    Notes NVARCHAR(500),

    CONSTRAINT FK_Customers_Genders
        FOREIGN KEY (GenderID)
        REFERENCES Genders(GenderID)
);
GO
--------------------------------------------------------------------


CREATE TABLE ServiceCategories
(
    CategoryID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    CategoryName NVARCHAR(100) NOT NULL UNIQUE,

    Description NVARCHAR(300),

    IsActive BIT NOT NULL DEFAULT 1
);
GO
--------------------------------------------------------------------


CREATE TABLE Services
(
    ServiceID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    CategoryID UNIQUEIDENTIFIER NOT NULL,

    ServiceName NVARCHAR(150) NOT NULL,

    Description NVARCHAR(500),

    DefaultPrice DECIMAL(12,2) NOT NULL,

    IsActive BIT NOT NULL DEFAULT 1,

    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Services_ServiceCategories
        FOREIGN KEY (CategoryID)
        REFERENCES ServiceCategories(CategoryID)
);
GO
--------------------------------------------------------------------


CREATE TABLE ServiceRequests
(
    RequestID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    CustomerID UNIQUEIDENTIFIER NOT NULL,

    RequestDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    Status NVARCHAR(30) NOT NULL DEFAULT N'Pending',

    Priority NVARCHAR(20) NOT NULL DEFAULT N'Medium',

    Description NVARCHAR(500),

    Notes NVARCHAR(500),

    CreatedBy UNIQUEIDENTIFIER NOT NULL,

    CONSTRAINT FK_ServiceRequests_Customers
        FOREIGN KEY (CustomerID)
        REFERENCES Customers(CustomerID),

    CONSTRAINT FK_ServiceRequests_Users
        FOREIGN KEY (CreatedBy)
        REFERENCES Users(UserID)
);
GO
--------------------------------------------------------------------


CREATE TABLE RequestDetails
(
    RequestDetailID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    RequestID UNIQUEIDENTIFIER NOT NULL,
    ServiceID UNIQUEIDENTIFIER NOT NULL,

    Quantity INT NOT NULL DEFAULT 1,

    UnitPrice DECIMAL(12,2) NOT NULL,

    Notes NVARCHAR(300),

    CONSTRAINT FK_RequestDetails_ServiceRequests
        FOREIGN KEY (RequestID)
        REFERENCES ServiceRequests(RequestID),

    CONSTRAINT FK_RequestDetails_Services
        FOREIGN KEY (ServiceID)
        REFERENCES Services(ServiceID),

    CONSTRAINT CK_RequestDetails_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_RequestDetails_UnitPrice
        CHECK (UnitPrice >= 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE Tasks
(
    TaskID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),

    RequestID UNIQUEIDENTIFIER NOT NULL,
    AssignedTo UNIQUEIDENTIFIER NOT NULL,

    TaskTitle NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500),

    Status NVARCHAR(30) NOT NULL DEFAULT N'Pending',
    Priority NVARCHAR(20) NOT NULL DEFAULT N'Medium',

    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    StartDate DATETIME2,
    DueDate DATETIME2,
    CompletedAt DATETIME2,

    EstimatedHours DECIMAL(6,2),
    ActualHours DECIMAL(6,2),

    CONSTRAINT FK_Tasks_ServiceRequests
        FOREIGN KEY (RequestID)
        REFERENCES ServiceRequests(RequestID),

    CONSTRAINT FK_Tasks_Employees
        FOREIGN KEY (AssignedTo)
        REFERENCES Employees(EmployeeID),

    CONSTRAINT CK_Tasks_EstimatedHours
        CHECK (EstimatedHours IS NULL OR EstimatedHours >= 0),

    CONSTRAINT CK_Tasks_ActualHours
        CHECK (ActualHours IS NULL OR ActualHours >= 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE Invoices
(
    InvoiceID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    RequestID UNIQUEIDENTIFIER NOT NULL UNIQUE,

    InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,

    InvoiceDate DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    DueDate DATETIME2 NULL,

    SubTotal DECIMAL(12,2) NOT NULL,

    DiscountAmount DECIMAL(12,2) NOT NULL
        DEFAULT 0,

    TaxAmount DECIMAL(12,2) NOT NULL
        DEFAULT 0,

    TotalAmount DECIMAL(12,2) NOT NULL,

    Status NVARCHAR(30) NOT NULL
        DEFAULT N'Unpaid',

    Notes NVARCHAR(500) NULL,

    IssuedBy UNIQUEIDENTIFIER NOT NULL,

    CONSTRAINT FK_Invoices_ServiceRequests
        FOREIGN KEY (RequestID)
        REFERENCES ServiceRequests(RequestID),

    CONSTRAINT FK_Invoices_Users
        FOREIGN KEY (IssuedBy)
        REFERENCES Users(UserID),

    CONSTRAINT CK_Invoices_SubTotal
        CHECK (SubTotal >= 0),

    CONSTRAINT CK_Invoices_DiscountAmount
        CHECK (DiscountAmount >= 0 AND DiscountAmount <= SubTotal),

    CONSTRAINT CK_Invoices_TaxAmount
        CHECK (TaxAmount >= 0),

    CONSTRAINT CK_Invoices_TotalAmount
        CHECK (TotalAmount >= 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE InvoiceDetails
(
    InvoiceDetailID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    InvoiceID UNIQUEIDENTIFIER NOT NULL,

    ServiceID UNIQUEIDENTIFIER NOT NULL,

    Description NVARCHAR(300) NOT NULL,

    Quantity INT NOT NULL
        DEFAULT 1,

    UnitPrice DECIMAL(12,2) NOT NULL,

    TotalPrice DECIMAL(12,2) NOT NULL,

    CONSTRAINT FK_InvoiceDetails_Invoices
        FOREIGN KEY (InvoiceID)
        REFERENCES Invoices(InvoiceID),

    CONSTRAINT FK_InvoiceDetails_Services
        FOREIGN KEY (ServiceID)
        REFERENCES Services(ServiceID),

    CONSTRAINT CK_InvoiceDetails_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_InvoiceDetails_UnitPrice
        CHECK (UnitPrice >= 0),

    CONSTRAINT CK_InvoiceDetails_TotalPrice
        CHECK (TotalPrice >= 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE Payments
(
    PaymentID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    InvoiceID UNIQUEIDENTIFIER NOT NULL,

    Amount DECIMAL(12,2) NOT NULL,

    PaymentDate DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    ReceivedBy UNIQUEIDENTIFIER NOT NULL,

    Notes NVARCHAR(300) NULL,

    CONSTRAINT FK_Payments_Invoices
        FOREIGN KEY (InvoiceID)
        REFERENCES Invoices(InvoiceID),

    CONSTRAINT FK_Payments_Users
        FOREIGN KEY (ReceivedBy)
        REFERENCES Users(UserID),

    CONSTRAINT CK_Payments_Amount
        CHECK (Amount > 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE InventoryItems
(
    ItemID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    ItemCode NVARCHAR(50) NOT NULL UNIQUE,

    ItemName NVARCHAR(150) NOT NULL,

    Description NVARCHAR(500) NULL,

    QuantityInStock INT NOT NULL,

    MinimumQuantity INT NOT NULL,

    PurchasePrice DECIMAL(12,2) NOT NULL,

    SellingPrice DECIMAL(12,2) NOT NULL,

    Unit NVARCHAR(20) NOT NULL,

    IsActive BIT NOT NULL
        DEFAULT 1,

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    Notes NVARCHAR(500) NULL,

    CONSTRAINT CK_InventoryItems_Quantity
        CHECK (QuantityInStock >= 0),

    CONSTRAINT CK_InventoryItems_MinimumQuantity
        CHECK (MinimumQuantity >= 0),

    CONSTRAINT CK_InventoryItems_PurchasePrice
        CHECK (PurchasePrice >= 0),

    CONSTRAINT CK_InventoryItems_SellingPrice
        CHECK (SellingPrice >= 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE TaskUsedItems
(
    TaskUsedItemID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    TaskID UNIQUEIDENTIFIER NOT NULL,

    ItemID UNIQUEIDENTIFIER NOT NULL,

    QuantityUsed INT NOT NULL,

    UnitCost DECIMAL(12,2) NOT NULL,

    UsedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    CONSTRAINT FK_TaskUsedItems_Tasks
        FOREIGN KEY (TaskID)
        REFERENCES Tasks(TaskID),

    CONSTRAINT FK_TaskUsedItems_InventoryItems
        FOREIGN KEY (ItemID)
        REFERENCES InventoryItems(ItemID),

    CONSTRAINT UQ_TaskUsedItems_Task_Item
        UNIQUE (TaskID, ItemID),

    CONSTRAINT CK_TaskUsedItems_QuantityUsed
        CHECK (QuantityUsed > 0),

    CONSTRAINT CK_TaskUsedItems_UnitCost
        CHECK (UnitCost >= 0)
);
GO
--------------------------------------------------------------------

CREATE TABLE ExpenseCategories
(
    CategoryID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    CategoryName NVARCHAR(100) NOT NULL UNIQUE,

    Description NVARCHAR(300) NULL,

    IsActive BIT NOT NULL
        DEFAULT 1,

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME()
);
GO
--------------------------------------------------------------------

CREATE TABLE Expenses
(
    ExpenseID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    CategoryID UNIQUEIDENTIFIER NOT NULL,

    Amount DECIMAL(12,2) NOT NULL,

    RecordedBy UNIQUEIDENTIFIER NOT NULL,

    PaidTo NVARCHAR(150) NULL,

    PaymentDate DATETIME2 NULL,

    Status NVARCHAR(20) NOT NULL
        DEFAULT N'Unpaid',

    Description NVARCHAR(500) NULL,

    CONSTRAINT FK_Expenses_ExpenseCategories
        FOREIGN KEY (CategoryID)
        REFERENCES ExpenseCategories(CategoryID),

    CONSTRAINT FK_Expenses_Users
        FOREIGN KEY (RecordedBy)
        REFERENCES Users(UserID),

    CONSTRAINT CK_Expenses_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_Expenses_Status
        CHECK (Status IN (N'Paid', N'Unpaid')),

    CONSTRAINT CK_Expenses_PaymentDate
        CHECK
        (
            (Status = N'Paid' AND PaymentDate IS NOT NULL)
            OR
            (Status = N'Unpaid' AND PaymentDate IS NULL)
        )
);
GO
--------------------------------------------------------------------

CREATE TABLE Notifications
(
    NotificationID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    Title NVARCHAR(150) NOT NULL,

    Message NVARCHAR(500) NOT NULL,

    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    NotificationType NVARCHAR(50) NOT NULL,

    RelatedID UNIQUEIDENTIFIER NULL
);
GO
--------------------------------------------------------------------

CREATE TABLE NotificationRecipients
(
    NotificationRecipientID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    NotificationID UNIQUEIDENTIFIER NOT NULL,

    UserID UNIQUEIDENTIFIER NOT NULL,

    IsRead BIT NOT NULL
        DEFAULT 0,

    CONSTRAINT FK_NotificationRecipients_Notifications
        FOREIGN KEY (NotificationID)
        REFERENCES Notifications(NotificationID),

    CONSTRAINT FK_NotificationRecipients_Users
        FOREIGN KEY (UserID)
        REFERENCES Users(UserID),

    CONSTRAINT UQ_NotificationRecipients_Notification_User
        UNIQUE (NotificationID, UserID)
);
GO
--------------------------------------------------------------------

CREATE TABLE RequestStatusHistory
(
    HistoryID UNIQUEIDENTIFIER PRIMARY KEY
        DEFAULT NEWID(),

    RequestID UNIQUEIDENTIFIER NOT NULL,

    OldStatus NVARCHAR(30) NULL,

    NewStatus NVARCHAR(30) NOT NULL,

    ChangedBy UNIQUEIDENTIFIER NOT NULL,

    ChangedAt DATETIME2 NOT NULL
        DEFAULT SYSDATETIME(),

    Notes NVARCHAR(300) NULL,

    CONSTRAINT FK_RequestStatusHistory_ServiceRequests
        FOREIGN KEY (RequestID)
        REFERENCES ServiceRequests(RequestID),

    CONSTRAINT FK_RequestStatusHistory_Users
        FOREIGN KEY (ChangedBy)
        REFERENCES Users(UserID)
);
--------------------------------------------------------------------