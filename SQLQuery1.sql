USE [p2857205]
GO

DECLARE	@return_value Int

EXEC	@return_value = [dbo].[sproc_tblCustomers_SelectAll]

SELECT	@return_value as 'Return Value'

GO
