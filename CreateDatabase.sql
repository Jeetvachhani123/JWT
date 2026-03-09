-- ============================================
-- JWT Exam Management System - Complete Database Script
-- ============================================
-- This script creates the entire database structure from scratch
-- Database Name: StudentExamDB
-- Server: GHOSTKINGS\SQLEXPRESS
-- ============================================

USE master;
GO

-- Drop database if exists (uncomment if needed)
-- ALTER DATABASE StudentExamDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
-- DROP DATABASE StudentExamDB;
-- GO

-- Create database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'StudentExamDB')
BEGIN
    CREATE DATABASE StudentExamDB
    ON PRIMARY
    (
        NAME = 'StudentExamDB',
        FILENAME = 'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\StudentExamDB.mdf',
        SIZE = 100MB,
        MAXSIZE = UNLIMITED,
        FILEGROWTH = 10MB
    )
    LOG ON
    (
        NAME = 'StudentExamDB_Log',
        FILENAME = 'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\StudentExamDB_Log.ldf',
        SIZE = 10MB,
        MAXSIZE = UNLIMITED,
        FILEGROWTH = 5MB
    );
END
GO

USE StudentExamDB;
GO

-- ============================================
-- 1. USERS TABLE (Base table - no dependencies)
-- ============================================
IF OBJECT_ID('Users', 'U') IS NOT NULL
    DROP TABLE Users;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(MAX) NOT NULL,
    Email NVARCHAR(450) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role INT NOT NULL, -- 1=Admin, 2=Student, 3=Teacher
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    
    CONSTRAINT CK_Users_Role CHECK (Role IN (1, 2, 3))
);
GO

CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Role ON Users(Role);
CREATE INDEX IX_Users_IsActive ON Users(IsActive);
GO

-- ============================================
-- 2. SUBJECTS TABLE (No dependencies)
-- ============================================
IF OBJECT_ID('Subjects', 'U') IS NOT NULL
    DROP TABLE Subjects;
GO

CREATE TABLE Subjects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL,
    Code NVARCHAR(50) NOT NULL, -- Changed from MAX to fixed length for indexing
    Description NVARCHAR(MAX) NOT NULL DEFAULT '',
    Credits INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

CREATE UNIQUE INDEX IX_Subjects_Code ON Subjects(Code);
GO

-- ============================================
-- 3. CLASSES TABLE (Depends on Users for ClassTeacherId)
-- ============================================
IF OBJECT_ID('Classes', 'U') IS NOT NULL
    DROP TABLE Classes;
GO

CREATE TABLE Classes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL,
    Section NVARCHAR(MAX) NOT NULL DEFAULT '',
    Capacity INT NOT NULL DEFAULT 30,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ClassTeacherId INT NULL,
    
    CONSTRAINT FK_Classes_Users_ClassTeacherId FOREIGN KEY (ClassTeacherId) 
        REFERENCES Users(Id) ON DELETE SET NULL,
    CONSTRAINT CK_Classes_Capacity CHECK (Capacity > 0)
);
GO

CREATE INDEX IX_Classes_ClassTeacherId ON Classes(ClassTeacherId);
GO

-- ============================================
-- 4. STUDENTS TABLE (Depends on Users)
-- ============================================
IF OBJECT_ID('Students', 'U') IS NOT NULL
    DROP TABLE Students;
GO

CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    StudentId NVARCHAR(50) NOT NULL, -- Changed from MAX to fixed length for indexing
    Department NVARCHAR(MAX) NOT NULL DEFAULT '',
    GradeLevel INT NOT NULL DEFAULT 1,
    EnrollmentDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_Students_Users_UserId FOREIGN KEY (UserId) 
        REFERENCES Users(Id) ON DELETE RESTRICT,
    CONSTRAINT CK_Students_GradeLevel CHECK (GradeLevel > 0)
);
GO

CREATE UNIQUE INDEX IX_Students_UserId ON Students(UserId);
CREATE INDEX IX_Students_StudentId ON Students(StudentId);
GO

-- ============================================
-- 5. QUESTIONS TABLE (Depends on Subjects and Users)
-- ============================================
IF OBJECT_ID('Questions', 'U') IS NOT NULL
    DROP TABLE Questions;
GO

CREATE TABLE Questions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SubjectId INT NOT NULL,
    Text NVARCHAR(MAX) NOT NULL,
    QuestionType INT NOT NULL DEFAULT 0, -- 0=MultipleChoice, 1=Descriptive
    OptionA NVARCHAR(MAX) NULL,
    OptionB NVARCHAR(MAX) NULL,
    OptionC NVARCHAR(MAX) NULL,
    OptionD NVARCHAR(MAX) NULL,
    CorrectOption NVARCHAR(MAX) NULL, -- For MCQ: 'A', 'B', 'C', or 'D'
    CorrectAnswerText NVARCHAR(MAX) NULL, -- For Descriptive questions
    Marks INT NOT NULL DEFAULT 1,
    Difficulty NVARCHAR(MAX) NOT NULL DEFAULT '',
    CreatedByUserId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_Questions_Subjects_SubjectId FOREIGN KEY (SubjectId) 
        REFERENCES Subjects(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Questions_Users_CreatedByUserId FOREIGN KEY (CreatedByUserId) 
        REFERENCES Users(Id) ON DELETE RESTRICT,
    CONSTRAINT CK_Questions_QuestionType CHECK (QuestionType IN (0, 1)),
    CONSTRAINT CK_Questions_Marks CHECK (Marks > 0)
);
GO

CREATE INDEX IX_Questions_SubjectId ON Questions(SubjectId);
CREATE INDEX IX_Questions_CreatedByUserId ON Questions(CreatedByUserId);
CREATE INDEX IX_Questions_QuestionType ON Questions(QuestionType);
GO

-- ============================================
-- 6. EXAMS TABLE (Depends on Users, Subjects, Classes)
-- ============================================
IF OBJECT_ID('Exams', 'U') IS NOT NULL
    DROP TABLE Exams;
GO

CREATE TABLE Exams (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(MAX) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL DEFAULT '',
    TotalQuestions INT NOT NULL DEFAULT 0,
    TotalMarks INT NOT NULL DEFAULT 0,
    PassingMarks INT NOT NULL DEFAULT 0,
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    DurationInMinutes INT NOT NULL DEFAULT 60,
    IsActive BIT NOT NULL DEFAULT 1,
    IsPublished BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedByUserId INT NULL,
    SubjectId INT NULL,
    ClassId INT NULL,
    
    CONSTRAINT FK_Exams_Users_CreatedByUserId FOREIGN KEY (CreatedByUserId) 
        REFERENCES Users(Id) ON DELETE SET NULL,
    CONSTRAINT FK_Exams_Subjects_SubjectId FOREIGN KEY (SubjectId) 
        REFERENCES Subjects(Id) ON DELETE SET NULL,
    CONSTRAINT FK_Exams_Classes_ClassId FOREIGN KEY (ClassId) 
        REFERENCES Classes(Id) ON DELETE SET NULL,
    CONSTRAINT CK_Exams_TimeRange CHECK (EndTime > StartTime),
    CONSTRAINT CK_Exams_Duration CHECK (DurationInMinutes > 0),
    CONSTRAINT CK_Exams_PassingMarks CHECK (PassingMarks >= 0 AND PassingMarks <= TotalMarks),
    CONSTRAINT CK_Exams_TotalMarks CHECK (TotalMarks >= 0)
);
GO

CREATE INDEX IX_Exams_CreatedByUserId ON Exams(CreatedByUserId);
CREATE INDEX IX_Exams_SubjectId ON Exams(SubjectId);
CREATE INDEX IX_Exams_ClassId ON Exams(ClassId);
CREATE INDEX IX_Exams_IsPublished ON Exams(IsPublished);
CREATE INDEX IX_Exams_IsActive ON Exams(IsActive);
CREATE INDEX IX_Exams_StartTime ON Exams(StartTime);
CREATE INDEX IX_Exams_EndTime ON Exams(EndTime);
GO

-- ============================================
-- 7. EXAMQUESTIONS TABLE (Junction table - Depends on Exams and Questions)
-- ============================================
IF OBJECT_ID('ExamQuestions', 'U') IS NOT NULL
    DROP TABLE ExamQuestions;
GO

CREATE TABLE ExamQuestions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExamId INT NOT NULL,
    QuestionId INT NOT NULL,
    QuestionOrder INT NOT NULL DEFAULT 1,
    
    CONSTRAINT FK_ExamQuestions_Exams_ExamId FOREIGN KEY (ExamId) 
        REFERENCES Exams(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ExamQuestions_Questions_QuestionId FOREIGN KEY (QuestionId) 
        REFERENCES Questions(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_ExamQuestions_Exam_Question UNIQUE (ExamId, QuestionId),
    CONSTRAINT CK_ExamQuestions_Order CHECK (QuestionOrder > 0)
);
GO

CREATE INDEX IX_ExamQuestions_ExamId ON ExamQuestions(ExamId);
CREATE INDEX IX_ExamQuestions_QuestionId ON ExamQuestions(QuestionId);
CREATE INDEX IX_ExamQuestions_Order ON ExamQuestions(ExamId, QuestionOrder);
GO

-- ============================================
-- 8. TEACHERSUBJECTS TABLE (Junction table - Depends on Users, Subjects, Classes)
-- ============================================
IF OBJECT_ID('TeacherSubjects', 'U') IS NOT NULL
    DROP TABLE TeacherSubjects;
GO

CREATE TABLE TeacherSubjects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TeacherId INT NOT NULL,
    SubjectId INT NOT NULL,
    ClassId INT NOT NULL,
    AssignedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_TeacherSubjects_Users_TeacherId FOREIGN KEY (TeacherId) 
        REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_TeacherSubjects_Subjects_SubjectId FOREIGN KEY (SubjectId) 
        REFERENCES Subjects(Id) ON DELETE CASCADE,
    CONSTRAINT FK_TeacherSubjects_Classes_ClassId FOREIGN KEY (ClassId) 
        REFERENCES Classes(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_TeacherSubjects_Unique UNIQUE (TeacherId, SubjectId, ClassId)
);
GO

CREATE INDEX IX_TeacherSubjects_TeacherId ON TeacherSubjects(TeacherId);
CREATE INDEX IX_TeacherSubjects_SubjectId ON TeacherSubjects(SubjectId);
CREATE INDEX IX_TeacherSubjects_ClassId ON TeacherSubjects(ClassId);
GO

-- ============================================
-- 9. STUDENTCLASSES TABLE (Junction table - Depends on Users and Classes)
-- ============================================
IF OBJECT_ID('StudentClasses', 'U') IS NOT NULL
    DROP TABLE StudentClasses;
GO

CREATE TABLE StudentClasses (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentUserId INT NOT NULL,
    ClassId INT NOT NULL,
    EnrolledDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_StudentClasses_Users_StudentUserId FOREIGN KEY (StudentUserId) 
        REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_StudentClasses_Classes_ClassId FOREIGN KEY (ClassId) 
        REFERENCES Classes(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_StudentClasses_Unique UNIQUE (StudentUserId, ClassId)
);
GO

CREATE INDEX IX_StudentClasses_StudentUserId ON StudentClasses(StudentUserId);
CREATE INDEX IX_StudentClasses_ClassId ON StudentClasses(ClassId);
GO

-- ============================================
-- 10. RESULTS TABLE (Depends on Users and Exams)
-- ============================================
IF OBJECT_ID('Results', 'U') IS NOT NULL
    DROP TABLE Results;
GO

CREATE TABLE Results (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ExamId INT NOT NULL,
    ObtainedMarks INT NOT NULL DEFAULT 0,
    Percentage DECIMAL(18,2) NOT NULL DEFAULT 0,
    IsPassed BIT NOT NULL DEFAULT 0,
    Grade NVARCHAR(MAX) NOT NULL DEFAULT '',
    AttemptedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    StudentId INT NULL, -- Legacy field, can be removed
    
    CONSTRAINT FK_Results_Users_UserId FOREIGN KEY (UserId) 
        REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Results_Exams_ExamId FOREIGN KEY (ExamId) 
        REFERENCES Exams(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Results_Students_StudentId FOREIGN KEY (StudentId) 
        REFERENCES Students(Id) ON DELETE NO ACTION,
    CONSTRAINT UQ_Results_User_Exam UNIQUE (UserId, ExamId),
    CONSTRAINT CK_Results_Percentage CHECK (Percentage >= 0 AND Percentage <= 100),
    CONSTRAINT CK_Results_ObtainedMarks CHECK (ObtainedMarks >= 0)
);
GO

CREATE INDEX IX_Results_UserId ON Results(UserId);
CREATE INDEX IX_Results_ExamId ON Results(ExamId);
CREATE INDEX IX_Results_StudentId ON Results(StudentId);
CREATE INDEX IX_Results_IsPassed ON Results(IsPassed);
CREATE INDEX IX_Results_AttemptedAt ON Results(AttemptedAt);
GO

-- ============================================
-- 11. STUDENTANSWERS TABLE (Depends on Results and Questions)
-- ============================================
IF OBJECT_ID('StudentAnswers', 'U') IS NOT NULL
    DROP TABLE StudentAnswers;
GO

CREATE TABLE StudentAnswers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ResultId INT NOT NULL,
    QuestionId INT NOT NULL,
    SelectedOption NVARCHAR(MAX) NULL, -- For MCQ: 'A', 'B', 'C', or 'D'
    AnswerText NVARCHAR(MAX) NULL, -- For Descriptive questions
    IsCorrect BIT NULL, -- NULL for descriptive questions (manual grading)
    MarksObtained INT NOT NULL DEFAULT 0,
    AnsweredAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT FK_StudentAnswers_Results_ResultId FOREIGN KEY (ResultId) 
        REFERENCES Results(Id) ON DELETE CASCADE,
    CONSTRAINT FK_StudentAnswers_Questions_QuestionId FOREIGN KEY (QuestionId) 
        REFERENCES Questions(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_StudentAnswers_Result_Question UNIQUE (ResultId, QuestionId),
    CONSTRAINT CK_StudentAnswers_MarksObtained CHECK (MarksObtained >= 0)
);
GO

CREATE INDEX IX_StudentAnswers_ResultId ON StudentAnswers(ResultId);
CREATE INDEX IX_StudentAnswers_QuestionId ON StudentAnswers(QuestionId);
CREATE INDEX IX_StudentAnswers_IsCorrect ON StudentAnswers(IsCorrect);
GO

-- ============================================
-- VERIFICATION QUERIES
-- ============================================

PRINT '========================================';
PRINT 'Database Creation Completed Successfully!';
PRINT '========================================';
GO

-- Check all tables
PRINT '';
PRINT 'Tables Created:';
SELECT 
    TABLE_NAME AS TableName,
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = t.TABLE_NAME) AS ColumnCount
FROM INFORMATION_SCHEMA.TABLES t
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- Check all foreign keys
PRINT '';
PRINT 'Foreign Keys Created:';
SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTableName,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName,
    CASE 
        WHEN fk.delete_referential_action = 0 THEN 'NO ACTION'
        WHEN fk.delete_referential_action = 1 THEN 'CASCADE'
        WHEN fk.delete_referential_action = 2 THEN 'SET NULL'
        WHEN fk.delete_referential_action = 3 THEN 'SET DEFAULT'
    END AS DeleteAction
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fc ON fk.object_id = fc.constraint_object_id
ORDER BY TableName, ForeignKeyName;
GO

-- Check all indexes
PRINT '';
PRINT 'Indexes Created:';
SELECT 
    OBJECT_NAME(object_id) AS TableName,
    name AS IndexName,
    type_desc AS IndexType,
    is_unique AS IsUnique
FROM sys.indexes
WHERE object_id > 100 AND type > 0
ORDER BY TableName, IndexName;
GO

-- Check constraints
PRINT '';
PRINT 'Check Constraints Created:';
SELECT 
    OBJECT_NAME(parent_object_id) AS TableName,
    name AS ConstraintName,
    definition AS ConstraintDefinition
FROM sys.check_constraints
WHERE parent_object_id > 100
ORDER BY TableName, ConstraintName;
GO

PRINT '';
PRINT '========================================';
PRINT 'Verification Complete!';
PRINT '========================================';
GO

