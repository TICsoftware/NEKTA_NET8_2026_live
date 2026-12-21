-- Enquiry list stored procedures for CMS ManageEnquiry pages.
-- Run against the same database that contains ContactUsEnquiry and SalesEnquiry.

CREATE OR ALTER PROCEDURE [dbo].[sp_GetContactUsEnquiryList]
(
    @FromDate DATE = NULL,
    @ToDate   DATE = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        FullName,
        Designation,
        Organisation,
        Email,
        Phone,
        CityId,
        InterestId,
        Query,
        Consent,
        EnquiryDate,
        EnquiryStatus,
        IPAddress
    FROM dbo.ContactUsEnquiry
    WHERE (@FromDate IS NULL OR CAST(EnquiryDate AS DATE) >= @FromDate)
      AND (@ToDate   IS NULL OR CAST(EnquiryDate AS DATE) <= @ToDate)
    ORDER BY EnquiryDate DESC, Id DESC;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_GetSalesEnquiryList]
(
    @FromDate DATE = NULL,
    @ToDate   DATE = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        FullName,
        Organisation,
        Email,
        Phone,
        InterestId,
        Query,
        EnquiryDate,
        EnquiryStatus,
        IPAddress
    FROM dbo.SalesEnquiry
    WHERE (@FromDate IS NULL OR CAST(EnquiryDate AS DATE) >= @FromDate)
      AND (@ToDate   IS NULL OR CAST(EnquiryDate AS DATE) <= @ToDate)
    ORDER BY EnquiryDate DESC, Id DESC;
END
GO
