# Security & Architecture Rules

## 1. Secret & Key Protection (Zero Leakage)
- NEVER commit, log, print, hardcode, or expose any internal API key, JWT secret, database password, Neon/Supabase token, or connection string in source files, frontend bundles, error messages, or GitHub commits.
- Only commit `.env.example` templates with blank placeholders. Keep real `.env` / `.env.local` files gitignored.
- Frontend apps may ONLY access public non-secret configuration (such as `VITE_API_BASE_URL`).

## 2. Backend Architecture (ASP.NET Core 10 — Clean Architecture + Modular Monolith)
- All 5 backend projects MUST sit side-by-side directly inside `backend/` under a single `Kitsune.sln` solution:
  - `backend/Kitsune.Domain/` — Entities, Value Objects, Result/Error primitives, Enums, and `Modules/{Identity, Dictionary, Learning, Assessment, Community}` domain models (zero project references).
  - `backend/Kitsune.Application/` — Shared Pagination/Interfaces and `Modules/{Identity, Dictionary, Learning, Assessment, Community}` use-case queries, commands, DTOs, and repository interfaces (references ONLY `Kitsune.Domain`).
  - `backend/Kitsune.Infrastructure/` — PostgreSQL/Neon Npgsql persistence and `Modules/{Identity, Dictionary, Learning, Assessment, Community}` repository implementations (references `Kitsune.Application`).
  - `backend/Kitsune.Api/` — Thin HTTP host, OpenAPI/Scalar, GlobalExceptionHandler, CORS, and `Endpoints/Modules/` Minimal API endpoint groups (references `Kitsune.Application` and `Kitsune.Infrastructure`).
  - `backend/Kitsune.Tests/` — xUnit test project in the same `Kitsune.sln`.
- Strict inward dependency flow is enforced by project references; bounded contexts inside `Modules/` stay isolated by namespace and contract.

## 3. Frontend Architecture (Feature-Sliced Design — FSD)
- Applies to `frontend/Kitsune.Web.User`, `frontend/Kitsune.Web.Admin`, and `frontend/Kitsune.App`:
  - Strict layer hierarchy (top can only import from lower layers):
    `app` -> `pages` -> `widgets` -> `features` -> `entities` -> `shared`
  - Slices expose public APIs through `index.ts`.
  - No cross-imports between sibling slices within the same layer.

## 4. Knowledge Graph (Graphify)
- Whenever `graphify-out/graph.json` exists, query the knowledge graph first for architectural exploration and update it (`graphify --update`) after significant structural additions.
