# Student Management System — ADO.NET Full-Stack Assignment

Stack: .NET 8 ASP.NET Core Web API, ADO.NET (`Microsoft.Data.SqlClient`), SQL Server, AngularJS 1.8, JWT, xUnit/Moq, Jasmine/Karma, GitHub, IIS Express.

## Prerequisites
- Visual Studio 2022 Community with ASP.NET and web development workload
- .NET 8 SDK
- SQL Server Express/Developer and SSMS
- Node.js LTS/npm
- Google Chrome (for Karma ChromeHeadless tests)
- Git

## 1. Database
Open SSMS, connect to your local SQL Server, open `database/01_CreateDatabase.sql`, and execute it.
Default connection string in `backend/StudentManagement.Api/appsettings.json`:
`Server=localhost;Database=StudentManagementDB;Trusted_Connection=True;TrustServerCertificate=True;`
For SQL Express, use `Server=localhost\\SQLEXPRESS;...` if that is your instance name.
Change the JWT key to a private random value of at least 32 characters. Do not commit real credentials.

## 2. Backend
Open `backend/StudentManagement.sln` in Visual Studio. Confirm the connection string. Set `StudentManagement.Api` as startup project and run the **IIS Express** profile. Swagger opens at `/swagger`. If IIS Express is not available, run the `https` project profile; the API project includes both profiles.

### API endpoints
| Method | Endpoint | Permission |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| GET | `/api/auth/me` | Authenticated |
| GET | `/api/students` | Student or Teacher |
| GET | `/api/students/{id}` | Student or Teacher |
| POST | `/api/students` | Teacher |
| PUT | `/api/students/{id}` | Teacher |
| DELETE | `/api/students/{id}` | Teacher |

Register a Teacher and Student account. Login returns a JWT. In Swagger click **Authorize** and enter `Bearer YOUR_TOKEN`. Student GET requests should work; Student POST/PUT/DELETE should return 403. Teacher can perform all CRUD operations.

For this assignment demo, registration lets the registrant choose Student or Teacher. In a production application, do not allow public self-selection of privileged Teacher roles; provision Teacher accounts through an administrator.

## 3. Frontend
From `frontend` run:
```bash
npm install
npx http-server -p 5500
```
Open `http://localhost:5500`. Update `API_BASE_URL` in `frontend/js/app.js` to the backend URL/port shown by Visual Studio. If HTTPS calls are blocked by the development certificate, open the backend HTTPS URL directly in the browser and trust the local development certificate.

## 4. Demo
1. Register/login as Teacher.
2. Add, edit, and delete student records.
3. Register/login as Student.
4. Confirm Student can view but does not see write controls.
5. Verify Student write requests are rejected by the API (403), not merely hidden in the UI.

Passwords are stored as BCrypt hashes. SQL queries are parameterized. This is an educational local assignment implementation; production deployment needs hardened secrets, restricted CORS, account provisioning, HTTPS, and additional operational controls.

## 5. Backend tests
In Visual Studio Test Explorer run all tests, or:
```bash
cd backend
dotnet test
```
Tests mock `IStudentRepository` with Moq and do not connect to SQL Server. They cover successful create/read/update, invalid input, missing/invalid IDs, and exception propagation. A provider-generated `SqlException` is not constructed in these unit tests; provider-specific database failures are better tested with integration tests.

## 6. Frontend tests
From `frontend`:
```bash
npm install
npm test
```
Karma uses ChromeHeadless. Tests cover successful and failed HTTP responses and Student/Teacher role visibility.

## 7. GitHub
From the project root:
```bash
git init
git add .
git commit -m "Initial ADO.NET student management application"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
git push -u origin main
```
Replace the remote URL with your repository.

## Architecture
AngularJS UI -> HTTP/JSON -> ASP.NET Core Controller -> Service -> ADO.NET Repository/DAL -> SQL Server.
The backend enforces roles using JWT claims and `[Authorize(Roles = "Teacher")]`. The frontend role check is for usability only; API authorization is the actual security boundary.

## Assignment mapping
- ADO.NET: SqlConnection, SqlCommand, SqlDataReader, parameterized SQL; no Entity Framework.
- CRUD: Create, Read, Update, Delete student records.
- Auth: registration, login, BCrypt password hashing, JWT.
- Roles: Student read-only, Teacher CRUD.
- Backend tests: xUnit + Moq, 7 tests.
- Frontend tests: Jasmine + Karma, success/failure and role tests.
- Local hosting: IIS Express profile.
## Git Workflow

- main: Stable production branch.
- develop: Integration branch.
- feature/student-management: Student management feature development.
