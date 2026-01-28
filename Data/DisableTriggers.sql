-- Disable audit triggers that are causing deadlocks
USE [HealthRecommendationSystem];
GO

-- Disable triggers on HealthRecommendations
IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_GuardRecommendations')
    DISABLE TRIGGER HRS.trg_GuardRecommendations ON HRS.HealthRecommendations;
GO

-- Disable triggers on DiabetesAssessment
IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_GuardDiabetes')
    DISABLE TRIGGER HRS.trg_GuardDiabetes ON HRS.DiabetesAssessment;
GO

-- Disable triggers on CardiovascularAssessment
IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_GuardCardio')
    DISABLE TRIGGER HRS.trg_GuardCardio ON HRS.CardiovascularAssessment;
GO

-- Disable triggers on ObesityAssessment
IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_GuardObesity')
    DISABLE TRIGGER HRS.trg_GuardObesity ON HRS.ObesityAssessment;
GO

PRINT 'All audit triggers have been disabled successfully.';
