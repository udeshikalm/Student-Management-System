# Student Management System (Full-Stack)

This project is a comprehensive student and course management system designed to demonstrate integration between multiple frontend and backend technologies.

 Project Overview
The system allows users to manage student records through a .NET API and view/manage course catalogs via a Spring Boot API. Two separate frontend applications (Angular and React) are provided to demonstrate cross-platform compatibility.

 Project Structure
```text
/
├── backend/
│   ├── dotnet-api         # ASP.NET Core Web API (Student Management)
│   └── springboot-api     # Spring Boot API (Course Management)
├── frontend/
│   ├── angular-app        # Angular 17+ Standalone Application
│   └── react-app          # React JS Application
├── scripts/
│   ├── mssql-students.sql # Database script for Students
│   └── mysql-courses.sql  # Database script for Courses
└── README.md

Technologies Used
Frontends: Angular (Standalone), React (Hooks, Axios)

Backends: ASP.NET Core 8.0, Spring Boot 3.x

Databases: Microsoft SQL Server, MySQL

Styling: Bootstrap 5

⚙️ Setup Instructions
1. Database Setup
Students Database: Run mssql-students.sql in your MSSQL Server to create the StudentDB.

Courses Database: Run mysql-courses.sql in your MySQL Server to create the CourseDB.

2. Backend Configuration
.NET API: Update the connection string in appsettings.json. Run using dotnet run.

Spring Boot API: Update application.properties with your MySQL credentials. Run using ./mvnw spring-boot:run.

3. Frontend Configuration
Navigate to each frontend folder (angular-app and react-app).

Install dependencies: npm install

Start the applications:

Angular: ng serve (Runs on http://localhost:4200)

React: npm start (Runs on http://localhost:3000)

Implementation Preview
CRUD Operations: Supports Creating, Reading, Updating, and Deleting student records.

Course Enrollment: Interactive course catalog with enrollment simulation.