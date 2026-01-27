using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthRecommendationProject.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "HRS");

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "HRS",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Salt = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "AuditLog",
                schema: "HRS",
                columns: table => new
                {
                    AuditId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RecordId = table.Column<int>(type: "int", nullable: true),
                    OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLog", x => x.AuditId);
                    table.ForeignKey(
                        name: "FK_AuditLog_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "HRS",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CardiovascularAssessment",
                schema: "HRS",
                columns: table => new
                {
                    AssessmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SmokingStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BloodPressureSystolic = table.Column<int>(type: "int", nullable: true),
                    BloodPressureDiastolic = table.Column<int>(type: "int", nullable: true),
                    CholesterolTotal = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CholesterolHDL = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CholesterolLDL = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    FamilyHistory = table.Column<bool>(type: "bit", nullable: false),
                    ExerciseFrequency = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ChestPain = table.Column<bool>(type: "bit", nullable: false),
                    Shortness = table.Column<bool>(type: "bit", nullable: false),
                    StressLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AssessmentDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardiovascularAssessment", x => x.AssessmentId);
                    table.ForeignKey(
                        name: "FK_CardiovascularAssessment_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "HRS",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DiabetesAssessment",
                schema: "HRS",
                columns: table => new
                {
                    AssessmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FamilyHistory = table.Column<bool>(type: "bit", nullable: false),
                    PhysicalActivityLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DietQuality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FastingGlucose = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    HbA1c = table.Column<decimal>(type: "decimal(4,2)", nullable: true),
                    FrequentUrination = table.Column<bool>(type: "bit", nullable: false),
                    ExcessiveThirst = table.Column<bool>(type: "bit", nullable: false),
                    UnexplainedWeightLoss = table.Column<bool>(type: "bit", nullable: false),
                    Fatigue = table.Column<bool>(type: "bit", nullable: false),
                    AssessmentDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiabetesAssessment", x => x.AssessmentId);
                    table.ForeignKey(
                        name: "FK_DiabetesAssessment_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "HRS",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthRecommendations",
                schema: "HRS",
                columns: table => new
                {
                    RecommendationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DiseaseType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RiskLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RiskScore = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    RecommendationText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LifestyleChanges = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DietaryRecommendations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExerciseRecommendations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicalAdvice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthRecommendations", x => x.RecommendationId);
                    table.ForeignKey(
                        name: "FK_HealthRecommendations_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "HRS",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ObesityAssessment",
                schema: "HRS",
                columns: table => new
                {
                    AssessmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    BMI = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    WaistCircumference = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    PhysicalActivityLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DietaryHabits = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MealsPerDay = table.Column<int>(type: "int", nullable: false),
                    SnackingFrequency = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WaterIntake = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SleepHours = table.Column<decimal>(type: "decimal(3,1)", nullable: false),
                    StressLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmotionalEating = table.Column<bool>(type: "bit", nullable: false),
                    AssessmentDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObesityAssessment", x => x.AssessmentId);
                    table.ForeignKey(
                        name: "FK_ObesityAssessment_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "HRS",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                schema: "HRS",
                columns: table => new
                {
                    ProfileId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Height = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.ProfileId);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "HRS",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLog_UserId",
                schema: "HRS",
                table: "AuditLog",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CardiovascularAssessment_UserId",
                schema: "HRS",
                table: "CardiovascularAssessment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DiabetesAssessment_UserId",
                schema: "HRS",
                table: "DiabetesAssessment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthRecommendations_UserId",
                schema: "HRS",
                table: "HealthRecommendations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ObesityAssessment_UserId",
                schema: "HRS",
                table: "ObesityAssessment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserId",
                schema: "HRS",
                table: "UserProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "HRS",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLog",
                schema: "HRS");

            migrationBuilder.DropTable(
                name: "CardiovascularAssessment",
                schema: "HRS");

            migrationBuilder.DropTable(
                name: "DiabetesAssessment",
                schema: "HRS");

            migrationBuilder.DropTable(
                name: "HealthRecommendations",
                schema: "HRS");

            migrationBuilder.DropTable(
                name: "ObesityAssessment",
                schema: "HRS");

            migrationBuilder.DropTable(
                name: "UserProfiles",
                schema: "HRS");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "HRS");
        }
    }
}
