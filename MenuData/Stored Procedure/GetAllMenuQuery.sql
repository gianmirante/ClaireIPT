CREATE PROCEDURE [dbo].[GetAllMenuQuery]
	@Code NVARCHAR(50)
AS
BEGIN
    SELECT * FROM Menu WHERE Code = @Code;
END