CREATE PROCEDURE [dbo].[GetStaff]
    @Id INT
AS
BEGIN
    SELECT * 
    FROM [dbo].[Staff]
    WHERE StaffId = @Id;
END;
GO
