# Kitsune System Architecture

## 1. High-Level Topology
Kitsune follows a clean, scalable monorepo split into four execution planes:

1. **Backend (`backend/Kitsune.sln`)** — ASP.NET Core 10 **Clean Architecture + Modular Monolith** with 5 side-by-side projects in one `.sln`:
   - `Kitsune.Domain`: Base entity primitives, `Result<T>`, `Error`, shared `Enum` definitions, and `Modules/{Identity, Dictionary, Learning, Assessment, Community}` entities.
   - `Kitsune.Application`: Pagination (`PagedRequest`, `PagedResult<T>`), database abstractions, and `Modules/{Identity, Dictionary, Learning, Assessment, Community}` use cases & repository contracts.
   - `Kitsune.Infrastructure`: PostgreSQL / Neon Npgsql connection normalization (`-pooler` PgBouncer safe), health probes, and `Modules/{Identity, Dictionary, Learning, Assessment, Community}` repository implementations.
   - `Kitsune.Api`: Composition root, OpenAPI/Scalar metadata, global exception handling (`ProblemDetails`), CORS, and `Endpoints/Modules/` Minimal API endpoints.
   - `Kitsune.Tests`: xUnit test project included directly in `Kitsune.sln`.
   - Bounded contexts inside `Modules/`:
     - **Identity**: `Users`, `Role`, `User_Role`, `OtpCodes`, `UserActivityLogs`
     - **Dictionary**: `Languages`, `VocabularyFolder`, `Vocabularies`, `VocabularyBookmarks`, `Radical`, `Kanji`, `KanjiStructures`, `KanjiComponents`, `KanjiBookmarks`, `GrammarPoints`, `GrammarExamples`
     - **Learning**: `Topics`, `Lessons`, `LessonItems`, `UserLessonProgress`, `SRSCards`, `SRSReviewLogs`, `SrsCardLessons`, `KnowledgeSkills`, `LearningEvidence`, `LearningKnowledgeStats`, `LearningStat`, `MinigameSessions`
     - **Assessment**: `QuizModes`, `Quizzes`, `QuizSources`, `QuizQuestions`, `QuizAttempts`, `UserQuizStats`, `Exams`, `ExamQuestions`, `ExamAttempts`, `ExamAttemptAnswers`
     - **Community**: `Posts`, `Comments`, `PostComments`, `Notification`, `SystemExceptionLogs`

2. **Web Frontends (`frontend/Kitsune.Web.User` & `frontend/Kitsune.Web.Admin`)** — React 19 + TypeScript + Vite using **Feature-Sliced Design (FSD)**:
   - Layers: `app/` -> `pages/` -> `widgets/` -> `features/` -> `entities/` -> `shared/`
   - Asynchronous AJAX filtering via TanStack Query without page reloads.
   - Synchronized `vi` / `en` / `ja` i18n dictionaries.
   - Custom SVG icon library only + `LoadingFox` Lottie indicator (`happy-fox.json`).

3. **Mobile App (`frontend/Kitsune.App`)** — React Native (Expo + TypeScript) using **Feature-Sliced Design (FSD)** sharing the same theme tokens, custom SVG icons, i18n structure, and `LoadingFox` component.

4. **AI Service (`ai-service/`)** — Python FastAPI microservice for future JLPT generation, Kanji mnemonic synthesis, and adaptive tutoring.

## 2. Database Environments
- **Source of Truth (Initial Migration)**: Supabase project `wzwwopifwhijewbmyywz` (43 public tables).
- **Local Development (DBeaver / PostgreSQL 18)**: `Kitsune-local`
- **Cloud Staging (Neon)**: `Kitsune-staging`
- **Cloud Production (Neon)**: `Kitsune-production`
