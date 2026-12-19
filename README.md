# Kitsune — Japanese Learning Platform

Kitsune is a redesigned modular platform for Japanese learners (N5–N1), combining Spaced Repetition (SRS), interactive Kanji & vocabulary lookup, grammar study, quizzes, JLPT mock exams, community discussions, and AI-assisted study tooling.

## Repository Structure

```text
Kitsune/
├── .agents/          # Engineering rules, changelog, and local-only feature registry
├── backend/          # ASP.NET Core 10 (Clean Architecture + Modular Monolith)
├── frontend/         # Feature-Sliced Design (FSD)
│   ├── Kitsune.Web.User/    # React + TypeScript + Vite learner portal
│   ├── Kitsune.Web.Admin/   # React + TypeScript + Vite administration portal
│   └── Kitsune.App/         # React Native (Expo + TypeScript) mobile app
├── ai-service/       # Python FastAPI service for AI-assisted Japanese learning
├── infrastructure/   # PostgreSQL schema, import automation, Docker, Neon config
├── docs/             # Architecture, database schema, API conventions, theme tokens
└── graphify-out/     # Queryable codebase and schema knowledge graph
```

## Quick Start

1. Copy `.env.example` to `.env.local` and configure `DATABASE_URL` (local PostgreSQL `Kitsune-local` or Neon `Kitsune-staging` / `Kitsune-production`).
2. Start backend API:
   ```powershell
   dotnet run --project backend/src/Kitsune.Api/Kitsune.Api.csproj
   ```
3. Build and run web apps:
   ```powershell
   npm run build
   npm run dev:web-user
   npm run dev:web-admin
   ```
4. Mobile app (`frontend/Kitsune.App`):
   ```powershell
   npm --prefix frontend/Kitsune.App start
   ```
