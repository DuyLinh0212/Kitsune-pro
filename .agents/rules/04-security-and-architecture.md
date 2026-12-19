# Security & Architecture Rules

## 1. Secret & Key Protection (Zero Leakage)
- NEVER commit, log, print, hardcode, or expose any internal API key, JWT secret, database password, Neon/Supabase token, or connection string in source files, frontend bundles, error messages, or GitHub commits.
- Only commit `.env.example` templates with blank placeholders. Keep real `.env` / `.env.local` files gitignored.
- Frontend apps may ONLY access public non-secret configuration (such as `VITE_API_BASE_URL`).

## 2. Backend Architecture (ASP.NET Core 10 — Clean Architecture + Modular Monolith)
- Structure `backend/src/` into:
  - `Kitsune.Api` (thin composition root & HTTP host)
  - `BuildingBlocks/` (`Kitsune.Shared.Domain`, `Kitsune.Shared.Application`, `Kitsune.Shared.Infrastructure`)
  - `Modules/<ModuleName>/` (`Identity`, `Dictionary`, `Learning`, `Assessment`, `Community`), each separated into `Domain`, `Application`, `Infrastructure`, and `Presentation`.
- Strict inward dependency flow: `Domain` depends on nothing; `Application` depends only on `Domain` + shared abstractions; `Infrastructure` implements persistence/external gateways; `Presentation` maps thin Minimal API endpoints to Application use cases.
- Modules MUST NOT reach directly into another module's `Infrastructure` DbContext.

## 3. Frontend Architecture (Feature-Sliced Design — FSD)
- Applies to `frontend/Kitsune.Web.User`, `frontend/Kitsune.Web.Admin`, and `frontend/Kitsune.App`:
  - Strict layer hierarchy (top can only import from lower layers):
    `app` -> `pages` -> `widgets` -> `features` -> `entities` -> `shared`
  - Slices expose public APIs through `index.ts`.
  - No cross-imports between sibling slices within the same layer.

## 4. Knowledge Graph (Graphify)
- Whenever `graphify-out/graph.json` exists, query the knowledge graph first for architectural exploration and update it (`graphify --update`) after significant structural additions.
