# Kitsune Changelog

All notable task completions are recorded below in reverse chronological order.

## [2026-12-19] Project Redesign & Monorepo Skeleton Initialization
- Initialized root monorepo structure: `.agents/`, `backend/`, `frontend/`, `ai-service/`, `infrastructure/`, `docs/`.
- Established `.agents/rules/` governing workflow hygiene, Kitsune warm parchment/vermilion theme, custom SVG icons, synchronized `vi`/`en`/`ja` i18n, zero fake data, AJAX filtering, Verb+Object+Context naming, Enum usage, function size bounds, secret hygiene, and local-only feature registry.
- Exported live PostgreSQL schema and data from Supabase project `wzwwopifwhijewbmyywz` (43 public tables).
- Scaffolded ASP.NET Core 10 backend combining Clean Architecture and Modular Monolith across 5 bounded contexts (`Identity`, `Dictionary`, `Learning`, `Assessment`, `Community`).
- Scaffolded Feature-Sliced Design (FSD) frontends: `Kitsune.Web.User` (React + Vite), `Kitsune.Web.Admin` (React + Vite), and `Kitsune.App` (React Native Expo), including `LoadingFox` (`happy-fox.json`) and custom SVG icon packs.
- Scaffolded Python FastAPI `ai-service/` and `infrastructure/` database automation + Neon deployment configuration (`neon.ts`).
- Provisioned Neon databases `Kitsune-production` (branch `production`) and `Kitsune-staging` (branch `staging`, copy-on-write) loaded with all 43 public tables (~705,000 rows, 130 MB).
- Configured Neon PgBouncer (`-pooler`) safety options and explicit `NpgsqlDbType` filter parameters across all 5 backend modules; verified end-to-end with `npm run build`, xUnit tests, and live API checks against Neon.
- Generated Graphify knowledge graph in `graphify-out/` (1,105 nodes, 2,140 edges, 67 communities).
