CREATE PROCEDURE [dbo].[DeleteMenu]
	  @Id INT
AS
BEGIN
    DELETE FROM Menus
    WHERE Id = @Id;
END
