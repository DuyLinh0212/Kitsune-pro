# Kitsune Changelog

All notable task completions are recorded below in reverse chronological order.

## [2026-12-19] Multi-Target Database Selection (`DATABASE_TARGET`) & Local Env Helper
- Added `DatabaseTargetEnvironment` (`Local`, `Staging`, `Production`) and `PostgresConnectionStringResolver.ResolveTargetConnectionString` so the backend switches cleanly across `Kitsune-local`, `Kitsune-staging`, and `Kitsune-production` via `DATABASE_TARGET`.
- Added one-command interactive scripts `infrastructure/database/setup-local-db.ps1` and `infrastructure/database/configure-local-env.ps1` and documented `DATABASE_TARGET` + `DATABASE_URL_LOCAL` in `.env.example`.
- Hardened `infrastructure/database/import-postgres.ps1` for PowerShell 5.1 native command stderr handling.

## [2026-12-19] Full Backend API Migration (Supabase -> ASP.NET Core 10 + Direct PostgreSQL/Neon)
- Added JWT Bearer authentication (`Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.IdentityModel.JsonWebTokens`), PBKDF2-SHA256 `PasswordHashService`, policy-based authorization (`AuthenticatedUser`, `AdminOnly`), and standardized `ApiResultMapper`.
- Implemented pure domain services & enums in `Kitsune.Domain`: `SrsScheduler` (8-box Leitner), `ExamAnswerGrader` (15 JLPT types including whitespace-insensitive `SentenceOrder`), `KnowledgeSkillClassifier`, `JapaneseTextParser`, and `EnumDatabaseMapper`.
- Migrated all legacy Web User, Web Admin, and Mobile API capabilities across 5 bounded contexts + System endpoints:
  - **Auth & Identity (`/api/auth`, `/api/identity`)**: Login, Register, OTP Forgot/Reset Password, Profile + Avatar + Stats, Admin User CRUD, Verification/Status toggles, Role replacement, Activity Logs.
  - **System (`/api/system`)**: Admin Dashboard KPIs (real SQL language breakdown + 7-day growth series), Unified System Logs (`Quiz`, `Srs`, `Activity`, `Exception`), Global Quick Search.
  - **Dictionary (`/api/dictionary`)**: Languages, Radicals CRUD, Folders CRUD + Move + Copy (with `_kitsuneItemType` duplicate guard and `KanjiComponents` auto-sync), Vocabularies CRUD + Ranked Search + Random + Bookmarks + Add-to-SRS, Kanji CRUD + Structures + Bookmarks, Grammar CRUD + Examples + Soft Delete/Restore.
  - **Learning & SRS (`/api/learning`)**: Global/Folder/Lesson SRS sessions, SRS Overview stats, Atomic Flashcard & Quiz Reviews (`SRSCards` + `SRSReviewLogs`), Topics/Lessons CRUD + Draft-only deletion guard + Kanji auto-expansion, Lesson Progress + SRS sync, Minigames, Idempotent Knowledge Graph evidence ingestion & profiles, User Learning Stats (streak/XP/weekly), SQL Leaderboard.
  - **Assessment (`/api/assessment`)**: Quiz Modes, Quizzes CRUD (safe transactional `Posts.QuizId` detach on delete), Dynamic + Static question delivery, Quiz Attempts + atomic `UserQuizStats` upsert, JLPT Exams CRUD (soft/restore/permanent delete), Server-side Exam Grading + Attempt history.
  - **Community (`/api/community`)**: Posts CRUD + atomic Likes, 2-level nested Post Comments + auto-notifications with real inserted comment IDs, Item Comments (`Comments`), User Notifications + Read/Read-All.
- Fixed real schema constraint issues found during live staging verification (`CK_SRSCard_Target` on folder/vocab/kanji deletion, dependent rows on user deletion, `Posts.QuizId` FK on quiz deletion).
- Verified with `dotnet build --configuration Release` (0 warnings, 0 errors), 22/22 xUnit tests, read-only smoke tests on Neon `Kitsune-production`, and full E2E write+cleanup tests on Neon `Kitsune-staging`.

## [2026-12-19] Backend Clean Architecture Flat Layout Refactor (`Kitsune.sln`)
- Refactored `backend/` from nested `src/` + `tests/` + `.slnx` into 5 flat side-by-side projects (`Kitsune.Domain`, `Kitsune.Application`, `Kitsune.Infrastructure`, `Kitsune.Api`, `Kitsune.Tests`) inside a single standard `backend/Kitsune.sln`.
- Preserved Modular Monolith bounded contexts (`Identity`, `Dictionary`, `Learning`, `Assessment`, `Community`) as dedicated `Modules/` folders inside each Clean Architecture layer.
- Synchronized root `package.json`, `.agents/rules/04-security-and-architecture.md`, `docs/architecture/OVERVIEW.md`, `README.md`, and rebuilt Graphify knowledge graph.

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
