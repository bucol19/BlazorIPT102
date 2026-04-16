CREATE PROCEDURE [dbo].[CreateStaff]
    @StaffName NVARCHAR(200),
    @ContactNumber NVARCHAR(50) = NULL,
    @Address NVARCHAR(500) = NULL,
    @Position NVARCHAR(100) = NULL
AS
BEGIN
    INSERT INTO [dbo].[Staff] (StaffName, ContactNumber, Address, Position)
    VALUES (@StaffName, @ContactNumber, @Address, @Position);
END;
GO
