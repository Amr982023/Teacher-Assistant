# Center App — Novexus Solutions

Teacher-assistant / language-center management system. Originally a WinForms
desktop app; this package adds a REST API layer on top of the existing
Domain/Application/Infrastructure and a modern React front-end, so the whole
thing can run as a single self-contained web app (and be published as one
`.exe` with the UI baked in).

## What's in this package

```
backend/
  Domain/          # unchanged business entities + new Role/Permissions/NotificationLog
  Application/      # unchanged business services + new Auth/Role services, DTOs
  Infrastructure/    # unchanged EF Core/repositories + new Jwt/WhatsApp/Backup/License/Notification services
  Api/              # NEW — ASP.NET Core 9 Web API + JWT auth + serves the React build
  CenterApp.sln
client/              # NEW — React 19 + Vite + Tailwind v4, glassmorphism UI
build-client.sh / .ps1   # builds the React app and copies it into Api/wwwroot
```

The original WinForms `Presentation` project was intentionally **not** carried
over — this package replaces it with the API + React front-end. If you still
need the desktop app, keep a copy of your original solution.

## Prerequisites

- .NET 9 SDK
- Node.js 20+ and npm
- SQL Server (LocalDB, Express, or full) — connection string in `backend/Api/appsettings.json`

## 1. Configure

Edit `backend/Api/appsettings.json`:

- `ConnectionStrings:DefaultConnection` — your SQL Server instance.
- `Jwt:Secret` — replace with a random string, **32+ characters**, and keep it secret.
- `EmailSettings` — SMTP/Gmail app-password credentials used for the "e-mail
  first" leg of notifications (uses the existing `EmailService`).
- `WhatsApp:QueueFolder` — a folder your WhatsApp Desktop automation helper
  (AutoHotkey, same pattern as the existing WhatsAppHelper project) watches
  and drains. The API only *writes* JSON job files here; sending is still
  performed by the desktop helper, exactly like the existing WhatsApp
  integration pattern in this codebase.
- `Backup:OutputPath` — where nightly `.bak` files are written.
- `CenterSettings:CenterName` — the name used inside notification templates
  (separate from "Novexus Solutions", which is the software vendor shown in
  the UI footer/sidebar).

## 2. Add the new migration

The original codebase already ships with baseline EF Core migrations
(`Infrastructure/Migrations/*IntialCreate*`, etc.) — **don't recreate those**.
This package only adds new entities/columns on top of that baseline (`Role`,
`NotificationLog`, and `User.RoleId`/`User.IsActive`), so you just need one
new incremental migration. No `dotnet` SDK was available in the environment
that generated this package, so that migration couldn't be scaffolded here —
from `backend/`, run:

```bash
dotnet ef migrations add AddRolesPermissionsAndNotifications -p Infrastructure -s Api
dotnet ef database update -p Infrastructure -s Api
```

`Api/Program.cs` also calls `Database.Migrate()` on startup, so once the
migration exists, the schema will self-update on every launch.

## 3. Run in development

Terminal 1 — API:
```bash
cd backend/Api
dotnet run
```
By default it listens on `http://localhost:5080` (adjust in
`Properties/launchSettings.json` if you generate one, or pass `--urls`).

Terminal 2 — React dev server (hot reload, proxies `/api` to the port above):
```bash
cd client
npm install
npm run dev
```
Open `http://localhost:5173`.

## 4. First run — account bootstrap

There's no seeded user. The **first time** anyone opens the app, the backend
reports `hasUsers: false` and the front-end shows a **Register** screen
instead of Login. Whoever completes that form becomes the first account and
is automatically granted the built-in, full-access **Administrator** role.
Every registration after that goes through **Users → Add user** (admin-only)
with an explicit role assignment — the public `/api/auth/register` endpoint
refuses once any account exists.

## 5. Roles & permissions

Permissions are a 64-bit bitmask (`Domain/Common/Roles/Permissions.cs`).
**Roles → New role** shows every permission as a grouped checklist; combine
any subset into a custom role. The built-in **Administrator** role always has
every bit set and can't be edited or deleted, so there's always a way back in.

## 6. License activation

`ILicenseService`/`LicenseService` reuse the same machine-locked HMAC pattern
already used elsewhere in this codebase (MAC addresses + motherboard serial,
token stored in the Windows registry). It's a placeholder master serial —
replace `MasterSerial` in `Infrastructure/Services/License/LicenseService.cs`
with your real issued key before shipping. On non-Windows hosts (e.g. local
dev on macOS/Linux) license checks are bypassed so development isn't blocked.

## 7. Building the single executable

```bash
# from the repo root
./build-client.sh          # or build-client.ps1 on Windows
cd backend/Api
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
```

This produces `publish/CenterApp.Api.exe` — a single file that serves the API
**and** the React app (from the embedded `wwwroot`) on one port. Double-click
it (or run it) and open `http://localhost:5000` (or whatever port it binds
to — check the console output / `appsettings.json` `Kestrel` settings if you
add one).

## Scope notes / what to review before production

- **No EF Core migration is included** (see step 2) — this is the single
  most important thing to do before running the app.
- Several list/detail endpoints (Students, Groups, Exams, Payments, etc.)
  return the Domain entities directly rather than hand-mapped DTOs, to keep
  the initial delivery scoped. This works (circular references are guarded
  via `ReferenceHandler.IgnoreCycles`), but consider adding slim response
  DTOs per-entity as a follow-up for a tighter, more stable API contract.
- `GroupSchedules` has a working API but no dedicated front-end page yet
  (Sessions does the day-to-day scheduling UI); add one following the same
  pattern as the other feature pages if you need recurring weekly schedule
  management in the UI.
- Some nested list views may need additional `.Include()` calls in their
  repositories to show related names (e.g. group/exam names) inline instead
  of falling back to blank/`—`. `StudentRepository.GetAllAsync()`,
  `GroupService.GetAllAsync()`, `RoleRepository`, and `UserRepository` were
  already updated to eager-load what their pages need; if another list looks
  sparse, add a similar `.Include(...)` override following that same pattern.
- Notification templates are in `Infrastructure/Services/NotificationService.cs`,
  English-only for now — extend with additional languages the same way the
  original LinguaCore project did (bilingual raw strings per template).
- `NotificationsController.UpdateSettingAsync` is currently a no-op stub
  (matches the original code's placeholder); wire it to real persisted
  settings (e.g. a `NotificationSetting` table) if you need it to actually
  stick across restarts instead of reading from `appsettings.json`.
- This package was assembled without a .NET SDK available in the build
  environment, so the backend could not be compiled/run here. The React
  front-end **was** built successfully (`npm run build` succeeds). Please run
  a `dotnet build` after unzipping and fix any issues that turn up — every
  service interface/DTO/property name referenced from the API layer was
  manually cross-checked against the existing Domain/Application source, but
  a compiler pass is still the reliable final check.

## Novexus Solutions branding

- Sidebar footer: logo + "© Novexus Solutions" (dark/light aware).
- Every page footer: "© {year} Novexus Solutions. All rights reserved."
- Swap `src/components/layout/NovexusLogo.jsx` for your real logo file if
  you'd like something other than the generated "N" monogram used here.
