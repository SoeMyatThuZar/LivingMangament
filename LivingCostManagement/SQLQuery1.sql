CREATE TABLE Transactions
(
  Id INT IDENTITY(1,1) PRIMARY KEY,
  Type NVARCHAR(50),
  Name NVARCHAR(100),
  Amount DECIMAL(18,2)
);

ALTER TABLE Transactions
Add Category NVARCHAR(50);

