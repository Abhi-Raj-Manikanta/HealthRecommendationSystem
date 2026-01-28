-- HEATH RECOMMENDATION SYSTEM - STORED PROCEDURES

USE [HealthRecommendationSystem];
GO

-- 1. Upsert User Profile
CREATE OR ALTER PROCEDURE HRS.sp_UpsertUserProfile
    @UserId INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @DateOfBirth DATETIME,
    @Gender NVARCHAR(20),
    @Height DECIMAL(5,2) = NULL,
    @Weight DECIMAL(5,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM HRS.UserProfiles WHERE UserId = @UserId)
    BEGIN
        UPDATE HRS.UserProfiles
        SET FirstName = @FirstName,
            LastName = @LastName,
            DateOfBirth = @DateOfBirth,
            Gender = @Gender,
            Height = @Height,
            Weight = @Weight,
            UpdatedDate = GETDATE()
        WHERE UserId = @UserId;
        
        SELECT ProfileId FROM HRS.UserProfiles WHERE UserId = @UserId;
    END
    ELSE
    BEGIN
        INSERT INTO HRS.UserProfiles (UserId, FirstName, LastName, DateOfBirth, Gender, Height, Weight, CreatedDate, UpdatedDate)
        VALUES (@UserId, @FirstName, @LastName, @DateOfBirth, @Gender, @Height, @Weight, GETDATE(), GETDATE());
        
        SELECT CAST(SCOPE_IDENTITY() AS INT) AS ProfileId;
    END
END;
GO

-- 2. Insert Diabetes Assessment
CREATE OR ALTER PROCEDURE HRS.sp_InsertDiabetesAssessment
    @UserId INT,
    @FamilyHistory BIT,
    @PhysicalActivityLevel NVARCHAR(50),
    @DietQuality NVARCHAR(50),
    @FastingGlucose DECIMAL(5,2) = NULL,
    @HbA1c DECIMAL(4,2) = NULL,
    @FrequentUrination BIT,
    @ExcessiveThirst BIT,
    @UnexplainedWeightLoss BIT,
    @Fatigue BIT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO HRS.DiabetesAssessment (
        UserId, FamilyHistory, PhysicalActivityLevel, DietQuality, 
        FastingGlucose, HbA1c, FrequentUrination, ExcessiveThirst, 
        UnexplainedWeightLoss, Fatigue, AssessmentDate
    )
    VALUES (
        @UserId, @FamilyHistory, @PhysicalActivityLevel, @DietQuality, 
        @FastingGlucose, @HbA1c, @FrequentUrination, @ExcessiveThirst, 
        @UnexplainedWeightLoss, @Fatigue, GETDATE()
    );
    
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS AssessmentId;
END;
GO

-- 3. Insert Cardiovascular Assessment
CREATE OR ALTER PROCEDURE HRS.sp_InsertCardiovascularAssessment
    @UserId INT,
    @SmokingStatus NVARCHAR(50),
    @BloodPressureSystolic INT = NULL,
    @BloodPressureDiastolic INT = NULL,
    @CholesterolTotal DECIMAL(5,2) = NULL,
    @CholesterolHDL DECIMAL(5,2) = NULL,
    @CholesterolLDL DECIMAL(5,2) = NULL,
    @FamilyHistory BIT,
    @ExerciseFrequency NVARCHAR(50),
    @ChestPain BIT,
    @Shortness BIT,
    @StressLevel NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO HRS.CardiovascularAssessment (
        UserId, SmokingStatus, BloodPressureSystolic, BloodPressureDiastolic,
        CholesterolTotal, CholesterolHDL, CholesterolLDL, FamilyHistory,
        ExerciseFrequency, ChestPain, Shortness, StressLevel, AssessmentDate
    )
    VALUES (
        @UserId, @SmokingStatus, @BloodPressureSystolic, @BloodPressureDiastolic,
        @CholesterolTotal, @CholesterolHDL, @CholesterolLDL, @FamilyHistory,
        @ExerciseFrequency, @ChestPain, @Shortness, @StressLevel, GETDATE()
    );
    
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS AssessmentId;
END;
GO

-- 4. Insert Obesity Assessment
CREATE OR ALTER PROCEDURE HRS.sp_InsertObesityAssessment
    @UserId INT,
    @BMI DECIMAL(5,2) = NULL,
    @WaistCircumference DECIMAL(5,2) = NULL,
    @PhysicalActivityLevel NVARCHAR(50),
    @DietaryHabits NVARCHAR(50),
    @MealsPerDay INT,
    @SnackingFrequency NVARCHAR(50),
    @WaterIntake NVARCHAR(50),
    @SleepHours DECIMAL(3,1),
    @StressLevel NVARCHAR(50),
    @EmotionalEating BIT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO HRS.ObesityAssessment (
        UserId, BMI, WaistCircumference, PhysicalActivityLevel, DietaryHabits,
        MealsPerDay, SnackingFrequency, WaterIntake, SleepHours, StressLevel,
        EmotionalEating, AssessmentDate
    )
    VALUES (
        @UserId, @BMI, @WaistCircumference, @PhysicalActivityLevel, @DietaryHabits,
        @MealsPerDay, @SnackingFrequency, @WaterIntake, @SleepHours, @StressLevel,
        @EmotionalEating, GETDATE()
    );
    
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS AssessmentId;
END;
GO

-- 5. Insert Health Recommendation
CREATE OR ALTER PROCEDURE HRS.sp_InsertHealthRecommendation
    @UserId INT,
    @DiseaseType NVARCHAR(50),
    @RiskLevel NVARCHAR(50),
    @RiskScore DECIMAL(5,2) = NULL,
    @RecommendationText NVARCHAR(MAX),
    @LifestyleChanges NVARCHAR(MAX) = NULL,
    @DietaryRecommendations NVARCHAR(MAX) = NULL,
    @ExerciseRecommendations NVARCHAR(MAX) = NULL,
    @MedicalAdvice NVARCHAR(MAX) = NULL,
    @AssessmentId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO HRS.HealthRecommendations (
        UserId, DiseaseType, RiskLevel, RiskScore, RecommendationText,
        LifestyleChanges, DietaryRecommendations, ExerciseRecommendations, MedicalAdvice, AssessmentId, CreatedDate
    )
    VALUES (
        @UserId, @DiseaseType, @RiskLevel, @RiskScore, @RecommendationText,
        @LifestyleChanges, @DietaryRecommendations, @ExerciseRecommendations, @MedicalAdvice, @AssessmentId, GETDATE()
    );
    
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS RecommendationId;
END;
GO

-- 6. Register User
CREATE OR ALTER PROCEDURE HRS.sp_RegisterUser
    @Email NVARCHAR(256),
    @PasswordHash NVARCHAR(MAX),
    @Salt NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO HRS.Users (Email, PasswordHash, Salt, CreatedDate, IsActive)
    VALUES (@Email, @PasswordHash, @Salt, GETDATE(), 1);
    
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS UserId;
END;
GO

-- 7. Update Last Login
CREATE OR ALTER PROCEDURE HRS.sp_UpdateLastLogin
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE HRS.Users
    SET LastLoginDate = GETDATE()
    WHERE UserId = @UserId;
END;
GO

-- 8. Insert Audit Log
CREATE OR ALTER PROCEDURE HRS.sp_InsertAuditLog
    @UserId INT = NULL,
    @Action NVARCHAR(100),
    @TableName NVARCHAR(100) = NULL,
    @RecordId INT = NULL,
    @OldValues NVARCHAR(MAX) = NULL,
    @NewValues NVARCHAR(MAX) = NULL,
    @IPAddress NVARCHAR(50) = NULL,
    @UserAgent NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO HRS.AuditLog (
        UserId, [Action], TableName, RecordId, OldValues, 
        NewValues, IPAddress, UserAgent, [Timestamp]
    )
    VALUES (
        @UserId, @Action, @TableName, @RecordId, @OldValues, 
        @NewValues, @IPAddress, @UserAgent, GETDATE()
    );
END;
GO
-- 9. Delete Health Recommendation
CREATE OR ALTER PROCEDURE HRS.sp_DeleteHealthRecommendation
    @RecommendationId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT OFF;
    
    DECLARE @AssessmentId INT;
    DECLARE @DiseaseType NVARCHAR(50);
    
    -- Get assessment details
    SELECT @AssessmentId = AssessmentId, @DiseaseType = DiseaseType
    FROM HRS.HealthRecommendations WITH (NOLOCK)
    WHERE RecommendationId = @RecommendationId AND UserId = @UserId;
    
    -- Cascading Deletes
    IF @AssessmentId IS NOT NULL
    BEGIN
        IF @DiseaseType = 'Diabetes'
            DELETE FROM HRS.DiabetesAssessment WHERE AssessmentId = @AssessmentId AND UserId = @UserId;
        ELSE IF @DiseaseType = 'Cardiovascular'
            DELETE FROM HRS.CardiovascularAssessment WHERE AssessmentId = @AssessmentId AND UserId = @UserId;
        ELSE IF @DiseaseType = 'Obesity'
            DELETE FROM HRS.ObesityAssessment WHERE AssessmentId = @AssessmentId AND UserId = @UserId;
    END

    -- Final record deletion
    DELETE FROM HRS.HealthRecommendations
    WHERE RecommendationId = @RecommendationId AND UserId = @UserId;
END;
GO
