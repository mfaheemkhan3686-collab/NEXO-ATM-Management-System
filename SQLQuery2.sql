-- SQL Server LocalDB Database Creation Script
-- This script creates the ATM database tables

-- Create Accounts Table
CREATE TABLE Accounts (
    AccountNumber NVARCHAR(50) PRIMARY KEY,
    HolderName NVARCHAR(100) NOT NULL,
    PIN NVARCHAR(4) NOT NULL,
    AccountType NVARCHAR(20) NOT NULL,
    Balance DECIMAL(18, 2) NOT NULL DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Create Transactions Table
CREATE TABLE Transactions (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    AccountNumber NVARCHAR(50) NOT NULL,
    TransactionType NVARCHAR(20) NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL,
    TransactionDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (AccountNumber) REFERENCES Accounts(AccountNumber)
);

-- Create indexes for better performance
CREATE INDEX IX_Transactions_AccountNumber ON Transactions(AccountNumber);
CREATE INDEX IX_Transactions_Date ON Transactions(TransactionDate);

-- Insert sample data (Optional)
INSERT INTO Accounts (AccountNumber, HolderName, PIN, AccountType, Balance)
VALUES
    ('1001', 'John Doe', '1234', 'Savings', 5000.00),
    ('1002', 'Jane Smith', '5678', 'Current', 3000.00);

-- Sample transactions
INSERT INTO Transactions (AccountNumber, TransactionType, Amount)
VALUES
    ('1001', 'Deposit', 1000.00),
    ('1001', 'Withdrawal', 500.00),
    ('1002', 'Deposit', 2000.00);
