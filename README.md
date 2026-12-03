# Student Management System – Server Side

A C# server-side application for managing student records using **ADO.NET, SQL Server, and Stored Procedures**.

This project focuses on implementing database operations through a structured data-access layer, handling SQL parameters, and managing CRUD operations efficiently.

##  Features

- **Create Student:** Add new students to the database.
- **Retrieve Students:** Get all students or retrieve a specific student by ID.
- **Update Student:** Modify existing student information.
- **Delete Student:** Remove student records using their IDs.
- **Stored Procedures:** Execute database operations through SQL Server stored procedures.
- **Parameterized Queries:** Pass parameters safely between C# and SQL Server.
- **Affected Rows Tracking:** Use SQL OUTPUT parameters to determine whether database operations succeeded.
- **Exception Handling:** Handle database-related exceptions.

## 🛠️ Technologies Used

- C#
- .NET
- ADO.NET
- SQL Server
- T-SQL
- Stored Procedures
- Visual Studio / VS Code

## 🏗️ Database Structure

**Database:** `StudentsDB`

**Table:** `Students`

| Column | Data Type |
|---|---|
| Id | INT |
| Name | NVARCHAR(100) |
| Age | INT |
| Grade | INT |
| Email | NVARCHAR(100) |

## 📂 Main Operations

| Operation | SQL Stored Procedure | ADO.NET Method |
|---|---|---|
| Create | SP_AddStudent | ExecuteNonQuery |
| Read All | SP_GetAllStudents | ExecuteReader |
| Read By ID | SP_GetStudentById | ExecuteReader |
| Update | SP_UpdateStudent | ExecuteNonQuery |
| Delete | SP_DeleteStudent | ExecuteNonQuery |



2. Open the project in Visual Studio or VS Code.

3. Create the `StudentsDB` database in SQL Server.

4. Create the `Students` table and execute the SQL stored procedures included in the project.

5. Configure your SQL Server connection string.

6. Build and run the application.

## 📚 What I Practiced

Through this project, I practiced:

- Connecting C# applications to SQL Server using ADO.NET.
- Working with `SqlConnection`, `SqlCommand`, and `SqlDataReader`.
- Executing stored procedures from C#.
- Using SQL parameters and `DBNull.Value`.
- Understanding `ExecuteNonQuery()`, `ExecuteScalar()`, and `ExecuteReader()`.
- Handling SQL Server OUTPUT parameters.
- Tracking affected rows using `@@ROWCOUNT`.
- Understanding `SET NOCOUNT ON`.
- Implementing CRUD operations with database-side logic.

## 🎯 Project Goal

The goal of this project is to strengthen my backend development fundamentals by understanding how C# applications communicate with relational databases and how to implement database operations using ADO.NET.

---

**Author:** Adel  
**Focus:** Backend Software Engineering | C# | .NET | SQL Server
