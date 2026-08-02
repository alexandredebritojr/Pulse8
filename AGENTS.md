# AGENTS.md

## Cursor Cloud specific instructions

Pulse8 is split across two repositories that are checked out side by side in the
cloud VM:

- Backend (this repo, .NET 8 API): `/agent/repos/pulse8`
- Frontend (Next.js 14): `/agent/repos/pulse8front/pulse8-frontend` (note the
  nested `pulse8-frontend/` subfolder)

To test anything end to end you need PostgreSQL, the API, and the frontend all
running. The startup snapshot already has the .NET 8 SDK and PostgreSQL 16
installed, and the update script refreshes NuGet/npm packages. It does **not**
start any services — start them yourself as described below.

### PostgreSQL (required, not auto-started)

The `postgres` server is installed but not started on boot. Start it and confirm
the `Pulse8Db` database exists (created during setup, credentials `postgres` /
`postgres` on port 5432):

```bash
sudo pg_ctlcluster 16 main start
PGPASSWORD=postgres psql -h 127.0.0.1 -U postgres -d Pulse8Db -c '\conninfo'
```

If `Pulse8Db` is ever missing, recreate it:

```bash
sudo -u postgres psql -c 'CREATE DATABASE "Pulse8Db";'
sudo -u postgres psql -d Pulse8Db -c 'CREATE EXTENSION IF NOT EXISTS "uuid-ossp"; CREATE EXTENSION IF NOT EXISTS "pgcrypto";'
```

The API creates all tables at startup via `EnsureCreatedAsync()` — there are no
EF migrations.

### Backend API (required)

Run from the repo root. The API needs a connection string and a JWT key at
runtime (both ship empty in `appsettings*.json`). **Important gotcha:** the
default `dotnet run` launch profile binds HTTPS on `:5001` with the untrusted
ASP.NET dev cert, and `UseHttpsRedirection` then 307-redirects plain HTTP calls
to that cert — which breaks the Next.js server-side proxy and browser calls. Run
HTTP-only with `--no-launch-profile` so no HTTPS port exists and no redirect
happens:

```bash
cd /agent/repos/pulse8
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=Pulse8Db;Username=postgres;Password=postgres'
export Jwt__Key='dev-local-super-secret-key-min-32-characters-long-000'   # must be >= 32 chars
export Jwt__Issuer='Pulse8'
export Jwt__Audience='Pulse8Users'
export ALLOWED_ORIGINS='http://localhost:3000'
export ASPNETCORE_ENVIRONMENT='Development'
ASPNETCORE_URLS='http://0.0.0.0:5000' dotnet run --no-launch-profile --project src/Pulse8.API
```

Health check: `curl http://localhost:5000/health` → `"Healthy ✅"`. Swagger UI is
at `http://localhost:5000/swagger`. `DATABASE_URL` is used as a fallback if
`ConnectionStrings__DefaultConnection` is empty.

Build/lint: `dotnet build Pulse8.sln` (0 errors; many nullable warnings are
pre-existing and expected). There are currently no automated test projects in
the solution.

### API behavior notes

- Registration (`POST /api/auth/register`) creates a user **and** an
  organization. `organizationState` maps to a `varchar(2)` column — a value
  longer than 2 chars makes the org insert fail with HTTP 500 while the user row
  may still be created (so login can succeed but the account then has no
  organization).
- Event creation and most org-scoped writes require the authenticated user to
  belong to an organization, otherwise you get
  `"User not authenticated or organization not found."`.
- The admin auto-seed in `Program.cs` is commented out; create accounts via
  `POST /api/auth/register`.

### Frontend

See `/agent/repos/pulse8front/AGENTS.md` for frontend run details. Key point:
the frontend requires a non-empty `NEXT_PUBLIC_GOOGLE_CLIENT_ID` in
`.env.local` or every page returns 500, and its `BACKEND_URL` /
`NEXT_PUBLIC_BACKEND_URL` must point at `http://localhost:5000` (plain HTTP).
