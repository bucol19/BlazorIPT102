CREATE PROCEDURE [dbo].[DeleteStaff]
    @Id INT
AS
BEGIN
    DELETE FROM [dbo].[Staff]
    WHERE StaffId = @Id;
END;
GO
