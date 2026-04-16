CREATE PROCEDURE [dbo].[UpdateStaff]
    @Id INT,
    @StaffName NVARCHAR(200),
    @ContactNumber NVARCHAR(50) = NULL,
    @Address NVARCHAR(500) = NULL,
    @Position NVARCHAR(100) = NULL
AS
BEGIN
    UPDATE [dbo].[Staff]
    SET StaffName = @StaffName,
        ContactNumber = @ContactNumber,
        Address = @Address,
        Position = @Position
    WHERE StaffId = @Id;
END;
GO
