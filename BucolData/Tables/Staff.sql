CREATE TABLE [dbo].[Staff]
(
    [StaffId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StaffName] NVARCHAR(200) NOT NULL,
    [ContactNumber] NVARCHAR(50) NULL,
    [Address] NVARCHAR(500) NULL,
    [Position] NVARCHAR(100) NULL
)
