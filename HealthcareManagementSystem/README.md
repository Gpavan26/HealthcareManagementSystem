# Healthcare Management System

Full-stack, role-based healthcare coordination platform.

**Stack:** React (Vite) · ASP.NET Core 10 Web API · MySQL via raw **ADO.NET** (no ORM/EF Core) · SignalR (real-time) · JWT auth · BCrypt password hashing.

## Default login (after seeding)
| Role | Email | Password |
|---|---|---|
| Doctor | doctor@test.com | Test@123 |
| Patient | patient@test.com | Test@123 |
| Nurse | nurse@test.com | Test@123 |
| Pharmacy | pharmacy@test.com | Test@123 |

The login page is pre-filled with the Doctor account. These only work once you've run `Scripts/seed.sql` (step 1 below) — the app has no hardcoded/bypass login; every request goes through the real API and database.

## Setup

### 1. Database
```bash
mysql -u root -p < backend/HealthcareAPI/Scripts/schema.sql
mysql -u root -p < backend/HealthcareAPI/Scripts/seed.sql
```
Verify it worked:
```sql
USE healthcare_db;
SELECT Email FROM Users;
```
You should see the 4 emails above. If this list is empty, login will always fail — this is the #1 cause of login issues.

### 2. Backend
Edit `backend/HealthcareAPI/appsettings.json`:
- `ConnectionStrings:MySqlConnection` — your MySQL password
- `Jwt:Key` — any long random string (32+ chars)

```bash
cd backend/HealthcareAPI
dotnet restore
dotnet run
```
Runs on `https://localhost:7100` (fixed via `Properties/launchSettings.json`). Swagger UI at `/swagger` — open this in a browser first to confirm the backend is actually up before troubleshooting the frontend.

If you get a "You must install or update .NET" runtime error, your installed .NET runtime doesn't match `net10.0` in `HealthcareAPI.csproj` — check `dotnet --list-runtimes` and adjust `<TargetFramework>` to match what's installed (e.g. `net8.0`), then delete `bin`/`obj` and rebuild.

### 3. Frontend
```bash
cd frontend
npm install
npm run dev
```
Runs on `http://localhost:5173`.

### 4. Log in
Go to `http://localhost:5173/login` — the form is pre-filled with `doctor@test.com` / `Test@123`. Click Log In.

## Project layout
```
backend/HealthcareAPI/
  Data/DbConnectionFactory.cs      # hands out MySqlConnection instances
  Repositories/                    # all SQL lives here (raw ADO.NET, parameterized)
  Controllers/                     # Auth, Doctor, Patient, Nurse, Pharmacy
  Hubs/ClinicalHub.cs              # SignalR hub, group-based broadcast
  Middleware/AuditLoggingMiddleware.cs
  Scripts/schema.sql               # run first
  Scripts/seed.sql                 # run second - creates default logins
  Program.cs                       # DI wiring, JWT, CORS, SignalR

frontend/src/
  api/axiosClient.js               # JWT-attached HTTP client (baseURL: https://localhost:7100/api)
  context/AuthContext.jsx
  signalr/connection.js
  pages/Login.jsx                  # pre-filled with default doctor login
  portals/                         # DoctorPortal, PatientPortal, NursePortal, PharmacyPortal
```

## Troubleshooting login
1. Confirm `SELECT Email FROM Users;` returns rows — if not, re-run `seed.sql`.
2. Confirm `https://localhost:7100/swagger` loads in your browser — if not, the backend isn't running or crashed on startup (check the terminal running `dotnet run`).
3. Open browser DevTools → Network tab → click Log In → check the `/api/auth/login` request's status code and response body.
4. If you see a CORS error in the console, confirm the frontend is on `http://localhost:5173` (matches `Program.cs` CORS policy).

## Security & compliance notes
- Passwords hashed with BCrypt, never stored/returned in plaintext.
- JWT-based auth; each controller is role-restricted with `[Authorize(Roles = "...")]`.
- Every non-GET API call is written to `AuditLogs` via `AuditLoggingMiddleware`, plus domain-specific detail per action.
- All SQL is parameterized — no string-concatenated queries anywhere.
