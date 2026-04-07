CREATE PROCEDURE [dbo].[SearchMenu]
	  @SearchText NVARCHAR(100)
AS
BEGIN
    SELECT Id, Code, Name, Price
    FROM Menus
    WHERE Code LIKE '%' + @SearchText + '%'
       OR Name LIKE '%' + @SearchText + '%'
    ORDER BY Id DESC;
END