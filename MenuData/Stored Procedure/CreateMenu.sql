CREATE PROCEDURE [dbo].[CreateMenu]
	 @Code NVARCHAR(50),
    @Name NVARCHAR(100),
    @Price DECIMAL(18,2)
AS
BEGIN
    INSERT INTO Menus (Code, Name, Price)
    VALUES (@Code, @Name, @Price);
END