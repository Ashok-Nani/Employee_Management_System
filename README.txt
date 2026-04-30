# Employee Management System - Mini Project 2

## Student Information
Name: Repana Ashok
Batch: B2-Dotnet with Python

## Project Overview
Full-stack Employee Management System with .NET 8 Web API backend and SQL Server database, connected to the frontend from Mini Project 1.

## Technology Stack
Backend: .NET 8 Web API
Database: SQL Server 2022
ORM: Entity Framework Core
Authentication: JWT + BCrypt
Frontend: HTML5, CSS3, Bootstrap 5, JavaScript, jQuery

## How to Run the Backend API
Step 1: cd EMS.API
Step 2: dotnet restore
Step 3: dotnet ef database update
Step 4: dotnet run

API runs at: http://localhost:5505
Swagger UI: http://localhost:5505/swagger

## How to Run the Frontend
Method 1: Open frontend/index.html in VS Code, right-click and select "Open with Live Server"
Method 2: Open directly in browser at http://127.0.0.1:5500

## Default Login Credentials
Username: admin
Password: admin123
Role: Admin

Note: New users can register as Viewer role.

## How to Run Backend Tests (NUnit)
Command: dotnet test EMS.Tests

## Test Results
Backend NUnit Tests: 25 tests passing
Frontend Jest Tests: 45 tests passing (from Mini Project 1)

## How to Run Frontend Tests (Jest)
Step 1: cd frontend
Step 2: npm install
Step 3: npm test

## Features Implemented
- JWT Authentication with BCrypt password hashing
- Role-based Authorization (Admin/Viewer)
- Server-side Search, Filter, Sort, Pagination
- Complete CRUD Operations (Add, Edit, Delete, View)
- Dashboard with KPI Cards
- Department Breakdown with Progress Bars
- Recent Employees Panel
- Swagger API Documentation with JWT Authorization
- NUnit + Moq Unit Tests (25 tests)
- Jest Unit Tests from Mini Project 1 (45 tests)

## Project Structure
EMS-MiniProject2/
  - EMS.API/ (Backend API - .NET 8)
  - EMS.Tests/ (NUnit Test Project)
  - frontend/ (Frontend updated from MP1)

## API Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | /api/auth/register | User registration |
| POST | /api/auth/login | User login |
| GET | /api/employees | Get paginated employees |
| GET | /api/employees/{id} | Get employee by ID |
| GET | /api/employees/dashboard | Get dashboard stats |
| POST | /api/employees | Create employee (Admin only) |
| PUT | /api/employees/{id} | Update employee (Admin only) |
| DELETE | /api/employees/{id} | Delete employee (Admin only) |

## Important Notes
- Run `dotnet ef database update` before starting the API for the first time
- Frontend runs on port 5500, Backend runs on port 5505
- CORS is configured to allow frontend origin
- Default admin user: `admin` / `admin123`

## Submission Date
17-04-2026