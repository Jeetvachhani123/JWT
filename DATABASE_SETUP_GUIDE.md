# Database Setup Guide

## Overview
This guide will help you set up the StudentExamDB database from scratch after deleting the existing database and migrations.

## Prerequisites
- SQL Server Management Studio (SSMS) installed
- SQL Server instance running: `GHOSTKINGS\SQLEXPRESS`
- Access to create databases

## Step-by-Step Instructions

### Step 1: Delete Existing Database (if exists)

**Option A: Using SSMS**
1. Open SQL Server Management Studio
2. Connect to: `GHOSTKINGS\SQLEXPRESS`
3. Expand "Databases"
4. Right-click on `StudentExamDB` → Delete
5. Check "Close existing connections"
6. Click OK

**Option B: Using SQL Script**
```sql
USE master;
GO
ALTER DATABASE StudentExamDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
DROP DATABASE StudentExamDB;
GO
```

### Step 2: Delete Migrations Folder

1. Navigate to: `JWT.Infrastructure/Migrations`
2. Delete the entire `Migrations` folder
3. Keep only the `Persistence` folder

### Step 3: Run the Database Script

1. Open SQL Server Management Studio (SSMS)
2. Connect to: `GHOSTKINGS\SQLEXPRESS`
3. Click "New Query" or press `Ctrl+N`
4. Open the file: `CreateDatabase.sql`
5. Review the script (it's well-commented)
6. Execute the entire script:
   - Press `F5` or
   - Click the "Execute" button or
   - Press `Ctrl+E`

### Step 4: Verify Database Creation

After running the script, you should see:
- ✅ "Database Creation Completed Successfully!"
- ✅ List of 11 tables created
- ✅ List of all foreign keys
- ✅ List of all indexes
- ✅ List of all check constraints

### Step 5: Verify Connection String

Ensure your `appsettings.json` has the correct connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=GHOSTKINGS\\SQLEXPRESS;Database=StudentExamDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

### Step 6: Test Your Application

1. Build your solution:
   ```bash
   dotnet build
   ```

2. Run your API:
   ```bash
   cd JWT.API
   dotnet run
   ```

3. Test the connection by calling:
   - `GET /swagger` - Should open Swagger UI
   - `POST /api/Auth/register` - Create a test user

## Database Structure

### Tables Created (11 total):

1. **Users** - User accounts (Admin, Student, Teacher)
2. **Students** - Student-specific information
3. **Subjects** - Course subjects
4. **Classes** - Class/grade information
5. **Questions** - Exam questions (MCQ and Descriptive)
6. **Exams** - Exam definitions
7. **ExamQuestions** - Many-to-many: Exams ↔ Questions
8. **TeacherSubjects** - Many-to-many: Teachers ↔ Subjects ↔ Classes
9. **StudentClasses** - Many-to-many: Students ↔ Classes
10. **Results** - Exam results/attempts
11. **StudentAnswers** - Individual answers for each question

### Key Features:

✅ **Proper Data Types**
- `SelectedOption` and `CorrectOption`: `nvarchar(max)` (supports longer answers)
- `QuestionType`: INT (0=MultipleChoice, 1=Descriptive)
- `UserRole`: INT (1=Admin, 2=Student, 3=Teacher)
- `Percentage`: `decimal(18,2)` (precise decimal)

✅ **Foreign Keys**
- All relationships properly defined
- Correct cascade/restrict behaviors
- Prevents orphaned records

✅ **Indexes**
- Indexed foreign keys for performance
- Unique constraints where needed
- Composite indexes for common queries

✅ **Constraints**
- Check constraints for data validation
- Unique constraints to prevent duplicates
- Default values for convenience

✅ **Delete Behaviors**
- `CASCADE`: Delete related records (e.g., delete Exam → delete ExamQuestions)
- `SET NULL`: Set foreign key to NULL (e.g., delete User → set CreatedByUserId to NULL)
- `RESTRICT`: Prevent deletion if related records exist (e.g., can't delete User if Student exists)
- `NO ACTION`: Similar to RESTRICT

## Creating Initial Users

After database creation, create users through your API:

### Create Admin User
```http
POST /api/Auth/register
Content-Type: application/json

{
  "fullName": "System Admin",
  "email": "admin@school.com",
  "password": "Admin@123",
  "role": "Admin"
}
```

### Create Teacher User
```http
POST /api/Auth/register
Content-Type: application/json

{
  "fullName": "John Teacher",
  "email": "teacher@school.com",
  "password": "Teacher@123",
  "role": "Teacher"
}
```

### Create Student User
```http
POST /api/Auth/register
Content-Type: application/json

{
  "fullName": "Jane Student",
  "email": "student@school.com",
  "password": "Student@123",
  "role": "Student"
}
```

## Troubleshooting

### Error: "Database already exists"
- Make sure you deleted the database first (Step 1)
- Or modify the script to drop it first

### Error: "Cannot create database"
- Check SQL Server permissions
- Ensure SQL Server service is running
- Verify connection string

### Error: "Foreign key constraint fails"
- Tables are created in the correct order
- If you see this, re-run the entire script from the beginning

### Error: "Login failed"
- Check your connection string
- Verify SQL Server authentication mode
- Ensure Windows Authentication is enabled

## Next Steps

1. ✅ Database created
2. ✅ Tables verified
3. ✅ Create initial users via API
4. ✅ Create subjects via Admin API
5. ✅ Create classes via Admin API
6. ✅ Assign teachers to subjects/classes
7. ✅ Enroll students in classes
8. ✅ Create questions via Teacher API
9. ✅ Create exams via Teacher API
10. ✅ Publish exams via Admin/Teacher API
11. ✅ Students can take exams

## Support

If you encounter any issues:
1. Check the verification queries output
2. Verify all 11 tables exist
3. Check foreign keys are created
4. Ensure indexes are present
5. Review error messages carefully

---

**Note**: This script creates a production-ready database structure with proper constraints, indexes, and relationships. All data types match your current entity models.


