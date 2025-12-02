-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Chani
-- Create date: 18/11/2025
-- Description:	create many products
-- =============================================
CREATE PROCEDURE CreateProducts_Proc 
	-- Add the parameters for the stored procedure here
	@Name varchar(20), 
	@Description varchar(100),
	@Price int, 
	@Picture varchar(100),
	@CategoryId int,
	@isDeleted bit,
	@LastId int OUTPUT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	INSERT INTO Proudct(Name,Description,Picture,Price,CategoryId,IsDeleted) 
				VALUES (@Name,@Description,@Picture,@Price,@CategoryId,@isDeleted)
    -- Insert statements for procedure here
	--SELECT @Name, @Description
	SET @LastId=@@IDENTITY
END
GO
