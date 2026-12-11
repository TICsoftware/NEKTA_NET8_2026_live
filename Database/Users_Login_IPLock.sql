-- ============================================================
-- Login IP lockout (max 2 wrong-password attempts / 5 minutes)
-- Run against the CMS database.
-- Depends on existing dbo.LoginLogs (Email, IPAddress, Status, LoginDate)
-- ============================================================

CREATE OR ALTER PROCEDURE [dbo].[Users_Login_CheckIPLock]
(
    @IPAddress NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FailedAttempts INT = 0;

    IF @IPAddress IS NOT NULL AND LTRIM(RTRIM(@IPAddress)) <> N''
    BEGIN
        SELECT @FailedAttempts = COUNT(1)
        FROM dbo.LoginLogs
        WHERE IPAddress = @IPAddress
          AND Status = N'Invalid Password'
          AND LoginDate >= DATEADD(MINUTE, -5, GETDATE());
    END

    SELECT
        CASE WHEN @FailedAttempts >= 2 THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsLocked,
        @FailedAttempts AS FailedAttempts;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[Users_Login]
(
    @username NVARCHAR(100),
    @IPAddress NVARCHAR(100) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsLocked BIT = 0;
    DECLARE @FailedAttempts INT = 0;

    -- Block further login attempts from the same IP after 2 wrong passwords in 5 minutes
    IF @IPAddress IS NOT NULL AND LTRIM(RTRIM(@IPAddress)) <> N''
    BEGIN
        SELECT @FailedAttempts = COUNT(1)
        FROM dbo.LoginLogs
        WHERE IPAddress = @IPAddress
          AND Status = N'Invalid Password'
          AND LoginDate >= DATEADD(MINUTE, -5, GETDATE());

        IF @FailedAttempts >= 2
            SET @IsLocked = 1;
    END

    IF @IsLocked = 1
    BEGIN
        SELECT
            CAST(0 AS INT) AS Id,
            CAST(NULL AS NVARCHAR(MAX)) AS Password,
            @username AS Username,
            CAST(0 AS INT) AS UserType,
            CAST(NULL AS NVARCHAR(MAX)) AS SecretKey,
            CAST(0 AS BIT) AS Is2FAEnabled,
            CAST(1 AS BIT) AS IsIPLocked;
        RETURN;
    END

    SELECT
        Id,
        Password,
        Username,
        UserType,
        SecretKey,
        Is2FAEnabled,
        CAST(0 AS BIT) AS IsIPLocked
    FROM dbo.Users
    WHERE Username = @username;
END
GO
