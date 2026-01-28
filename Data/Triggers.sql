-- HEATH RECOMMENDATION SYSTEM - GUARDRAIL & AUDIT TRIGGERS
-- This script implements active warnings and automated auditing for all clinical tables.

USE [HealthRecommendationSystem];
GO

-- 1. Universal Guardrail Procedure for Warnings
-- This is called by triggers to log "Direct Access" warnings and issue SQL messages.
CREATE OR ALTER PROCEDURE HRS.sp_LogDirectAccessWarning
    @UserId INT = NULL,
    @TableName NVARCHAR(100),
    @Action NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @AppName NVARCHAR(256) = APP_NAME();
    DECLARE @WarningMsg NVARCHAR(MAX) = 'WARNING: ' + @Action + ' operation detected on table ' + @TableName + ' via ' + @AppName + '. This action is being audited.';
    
    -- Display warning to the person making the change (Commented out to prevent application hang during raw SQL calls)
    -- RAISERROR (@WarningMsg, 10, 1) WITH NOWAIT;

    -- Log the warning into AuditLog
    INSERT INTO HRS.AuditLog (UserId, [Action], TableName, NewValues, Timestamp)
    VALUES (@UserId, 'DIRECT_CHANGE_WARNING', @TableName, @WarningMsg, GETDATE());
END;
GO

-- 2. Trigger for CardiovascularAssessment
CREATE OR ALTER TRIGGER HRS.trg_GuardCardio
ON HRS.CardiovascularAssessment
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action NVARCHAR(10) = CASE WHEN EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted) THEN 'UPDATE' WHEN EXISTS(SELECT * FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @UserId INT = (SELECT TOP 1 UserId FROM (SELECT UserId FROM inserted UNION SELECT UserId FROM deleted) t);
    EXEC HRS.sp_LogDirectAccessWarning @UserId, 'CardiovascularAssessment', @Action;
END;
GO

-- 3. Trigger for DiabetesAssessment
CREATE OR ALTER TRIGGER HRS.trg_GuardDiabetes
ON HRS.DiabetesAssessment
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action NVARCHAR(10) = CASE WHEN EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted) THEN 'UPDATE' WHEN EXISTS(SELECT * FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @UserId INT = (SELECT TOP 1 UserId FROM (SELECT UserId FROM inserted UNION SELECT UserId FROM deleted) t);
    EXEC HRS.sp_LogDirectAccessWarning @UserId, 'DiabetesAssessment', @Action;
END;
GO

-- 4. Trigger for ObesityAssessment
CREATE OR ALTER TRIGGER HRS.trg_GuardObesity
ON HRS.ObesityAssessment
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action NVARCHAR(10) = CASE WHEN EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted) THEN 'UPDATE' WHEN EXISTS(SELECT * FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @UserId INT = (SELECT TOP 1 UserId FROM (SELECT UserId FROM inserted UNION SELECT UserId FROM deleted) t);
    EXEC HRS.sp_LogDirectAccessWarning @UserId, 'ObesityAssessment', @Action;
END;
GO

-- 5. Trigger for HealthRecommendations
CREATE OR ALTER TRIGGER HRS.trg_GuardRecommendations
ON HRS.HealthRecommendations
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action NVARCHAR(10) = CASE WHEN EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted) THEN 'UPDATE' WHEN EXISTS(SELECT * FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @UserId INT = (SELECT TOP 1 UserId FROM (SELECT UserId FROM inserted UNION SELECT UserId FROM deleted) t);
    EXEC HRS.sp_LogDirectAccessWarning @UserId, 'HealthRecommendations', @Action;
END;
GO

-- 6. Trigger for User Account Changes (Users)
CREATE OR ALTER TRIGGER HRS.trg_GuardUsers
ON HRS.Users
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Action NVARCHAR(10) = CASE WHEN EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted) THEN 'UPDATE' WHEN EXISTS(SELECT * FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @UserId INT = (SELECT TOP 1 UserId FROM (SELECT UserId FROM inserted UNION SELECT UserId FROM deleted) t);
    EXEC HRS.sp_LogDirectAccessWarning @UserId, 'Users', @Action;
END;
GO

-- 7. Combined Audit & Guardrail for UserProfiles
CREATE OR ALTER TRIGGER HRS.trg_GuardProfiles
ON HRS.UserProfiles
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Automatic UpdatedDate management
    IF EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted)
    BEGIN
        UPDATE p SET UpdatedDate = GETDATE()
        FROM HRS.UserProfiles p JOIN inserted i ON p.ProfileId = i.ProfileId;
    END

    -- Warning Logic
    DECLARE @Action NVARCHAR(10) = CASE WHEN EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted) THEN 'UPDATE' WHEN EXISTS(SELECT * FROM inserted) THEN 'INSERT' ELSE 'DELETE' END;
    DECLARE @UserId INT = (SELECT TOP 1 UserId FROM (SELECT UserId FROM inserted UNION SELECT UserId FROM deleted) t);
    EXEC HRS.sp_LogDirectAccessWarning @UserId, 'UserProfiles', @Action;
END;
GO
