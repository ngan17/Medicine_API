CREATE TABLE Categories (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);


CREATE TABLE Medicines (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL,
    Unit NVARCHAR(50), -- hộp, vỉ, viên
    Description NVARCHAR(500),
    IsPrescriptionRequired BIT DEFAULT 0, -- có cần toa không
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Medicines_Category
        FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

CREATE TABLE Suppliers (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE MedicineBatches (
    Id INT PRIMARY KEY IDENTITY,
    MedicineId INT NOT NULL,
    SupplierId INT NOT NULL,
    BatchNumber NVARCHAR(100),
    ImportPrice DECIMAL(18,2),
    SellingPrice DECIMAL(18,2),
    Quantity INT,
    ExpiryDate DATE,
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Batches_Medicine
        FOREIGN KEY (MedicineId) REFERENCES Medicines(Id),

    CONSTRAINT FK_Batches_Supplier
        FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id)
);



CREATE TABLE Customers (
    Id INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(200),
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);


CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(200),
    Username NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(500),
    Role NVARCHAR(50), -- Admin / Staff
    CreatedAt DATETIME DEFAULT GETDATE()
);



CREATE TABLE Invoices (
    Id INT PRIMARY KEY IDENTITY,
    CustomerId INT,
    EmployeeId INT NOT NULL,
    TotalAmount DECIMAL(18,2),
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Invoices_Customer
        FOREIGN KEY (CustomerId) REFERENCES Customers(Id),

    CONSTRAINT FK_Invoices_Employee
        FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
);


CREATE TABLE InvoiceDetails (
    Id INT PRIMARY KEY IDENTITY,
    InvoiceId INT NOT NULL,
    BatchId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2),
    TotalPrice DECIMAL(18,2),

    CONSTRAINT FK_InvoiceDetails_Invoice
        FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id),

    CONSTRAINT FK_InvoiceDetails_Batch
        FOREIGN KEY (BatchId) REFERENCES MedicineBatches(Id)
);


CREATE TABLE ImportReceipts (
    Id INT PRIMARY KEY IDENTITY,
    SupplierId INT NOT NULL,
    EmployeeId INT NOT NULL,
    TotalAmount DECIMAL(18,2),
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Import_Supplier
        FOREIGN KEY (SupplierId) REFERENCES Suppliers(Id),

    CONSTRAINT FK_Import_Employee
        FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
);

CREATE TABLE ImportReceiptDetails (
    Id INT PRIMARY KEY IDENTITY,
    ImportReceiptId INT NOT NULL,
    MedicineId INT NOT NULL,
    Quantity INT,
    ImportPrice DECIMAL(18,2),
    ExpiryDate DATE,

    CONSTRAINT FK_ImportDetails_Import
        FOREIGN KEY (ImportReceiptId) REFERENCES ImportReceipts(Id),

    CONSTRAINT FK_ImportDetails_Medicine
        FOREIGN KEY (MedicineId) REFERENCES Medicines(Id)
);