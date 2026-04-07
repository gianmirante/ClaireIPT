CREATE PROCEDURE [dbo].[UpdateMenu]
        @Id INT,
    @Code NVARCHAR(50),
    @Name NVARCHAR(100),
    @Price DECIMAL(18,2)
AS
BEGIN
    UPDATE Menus
    SET Code = @Code,
        Name = @Name,
        Price = @Price
    WHERE Id = @Id;
END