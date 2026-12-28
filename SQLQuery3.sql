CREATE PROCEDURE sproc_tblCustomers_FilterByCustomerId
    @CustomerId INT
AS
BEGIN
    SELECT *
    FROM tblCustomers
    WHERE CustomerID = @CustomerId
END