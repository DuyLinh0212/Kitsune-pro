# Kitsune API & Coding Conventions

## Naming Convention (Verb + Object + Context)
All API endpoints, application services, repository methods, and frontend clients follow **Verb + Object + Context**:
- `loginByIdentifier`, `registerUserAccount`, `requestPasswordResetOtp`, `resetPasswordWithOtp`
- `searchUsersByFilter`, `replaceUserRoles`, `getAdminDashboardStats`, `searchGlobalCatalogByKeyword`
- `searchVocabulariesByFilter`, `copyItemToVocabularyFolder`, `toggleVocabularyBookmark`, `addVocabularyToSrs`
- `getFolderSrsSession`, `completeFlashcardReview`, `submitSrsQuizReview`, `ingestLearningEvidenceBatch`
- `deleteQuizSafely`, `submitQuizAttempt`, `createExamWithQuestions`, `submitExamAttempt`
- `createPostComment`, `incrementCommunityPostLikes`, `markAllNotificationsAsRead`

## Authentication & Authorization
- **JWT Bearer (`Authorization: Bearer <token>`)** backed by PBKDF2-SHA256 password hashing (`PasswordHashService`) and `Microsoft.IdentityModel.JsonWebTokens`.
- **Policies**:
  - `AllowAnonymous`: Public catalog reads & auth entrypoints.
  - `AuthenticatedUser`: User profile, folders, bookmarks, SRS, lesson progress, minigames, knowledge graph, quiz/exam creation & attempts, community interactions, notifications.
  - `AdminOnly` (`Role = ADMIN`): Identity/user administration, dashboard analytics, unified system logs, dictionary/learning catalog management, permanent exam deletion, system notification broadcast.

## Standard Query Filtering (AJAX)
Every collection endpoint supports query string filters and returns a typed `PagedResult<T>`:
- `keyword`: Free-text filter
- `jlptLevel`: Enum (`All`, `N5` .. `N1`)
- `page`: 1-based page number (default `1`)
- `pageSize`: Bounded page size (default `12`, max `50`)

## Error Responses
All errors conform to RFC 9457 `ProblemDetails` mapped via `ApiResultMapper` (`400`, `401`, `403`, `404`, `409`, `500`) without exposing stack traces, SQL fragments, or internal secrets.

---

## Complete REST Endpoint Catalog

### System (`/api/system`)
- `GET /api/system/health` — Live PostgreSQL connectivity check
- `GET /api/system/overview` — Live entity counts across core tables
- `GET /api/system/search?keyword=...` — Global quick-search across Posts, Quizzes, Vocabularies, Kanji
- `GET /api/system/dashboard-stats` *(Admin)* — Admin KPIs, 7-day growth %, SQL language breakdown, recent users, 7-day series
- `GET /api/system/logs` *(Admin)* — Filterable unified log stream (`Quiz`, `Srs`, `Activity`, `Exception`)

### Auth & Profile (`/api/auth`)
- `POST /api/auth/login` — Sign in via email or username
- `POST /api/auth/register` — Register new user account with default `USER` role
- `POST /api/auth/forgot-password` — Generate 6-digit password reset OTP (`OtpCodes`)
- `POST /api/auth/reset-password` — Verify OTP and update PBKDF2 password hash
- `GET /api/auth/me` *(Auth)* — Current user profile and roles
- `PATCH /api/auth/profile` *(Auth)* — Update full name, username, avatar URL
- `DELETE /api/auth/profile/avatar` *(Auth)* — Clear user avatar
- `GET /api/auth/profile/stats` *(Auth)* — User SRS vocab/kanji card counts and quiz attempt count

### Identity Administration (`/api/identity`, Admin)
- `GET /api/identity/users` — Paginated filter by `keyword`, `status`, `roleName`
- `GET /api/identity/users/{userId}` — Get user profile by ID
- `POST /api/identity/users` — Create user account with roles
- `PATCH /api/identity/users/{userId}` — Update user metadata and flags
- `PATCH /api/identity/users/{userId}/verification` — Toggle `IsVerified`
- `PATCH /api/identity/users/{userId}/status` — Toggle `IsActive`
- `PUT /api/identity/users/{userId}/roles` — Transactional replace of `User_Role` assignments
- `DELETE /api/identity/users/{userId}` — Transactional delete cleaning dependent rows
- `GET /api/identity/users/{userId}/activity-logs` — Combined user activity and quiz history
- `GET /api/identity/roles` — Role catalog

### Dictionary (`/api/dictionary`)
- `GET /api/dictionary/languages` — Active languages
- `GET /api/dictionary/radicals` — Radicals list with Kanji counts
- `POST /api/dictionary/radicals`, `PATCH /api/dictionary/radicals/{radicalId}`, `DELETE /api/dictionary/radicals/{radicalId}` *(Admin)*
- `GET /api/dictionary/folders`, `GET /api/dictionary/folders/{folderId}`
- `POST /api/dictionary/folders`, `PATCH /api/dictionary/folders/{folderId}`, `DELETE /api/dictionary/folders/{folderId}` *(Auth)*
- `POST /api/dictionary/folders/{folderId}/vocabularies/{vocabularyId}` *(Auth)* — Move vocabulary into folder
- `POST /api/dictionary/folders/{folderId}/vocabularies/copy` *(Auth)* — Copy vocabulary or Kanji into folder with `_kitsuneItemType` duplicate guard and `KanjiComponents` sync
- `GET /api/dictionary/vocabularies` — Paginated filter (`keyword`, `languageId`, `folderId`) with `kanjiComponents` & `isPinned`
- `GET /api/dictionary/vocabularies/search` — Ranked global vocabulary search
- `GET /api/dictionary/vocabularies/random` — Random vocabulary sample
- `GET /api/dictionary/vocabularies/{vocabularyId}` — Full vocabulary detail (`kanjiComponents`, `isPinned`, `isInSrs`)
- `POST /api/dictionary/vocabularies`, `PATCH /api/dictionary/vocabularies/{vocabularyId}`, `DELETE /api/dictionary/vocabularies/{vocabularyId}` *(Auth)*
- `GET /api/dictionary/vocabularies/{vocabularyId}/bookmark`, `POST /api/dictionary/vocabularies/{vocabularyId}/bookmark/toggle` *(Auth)*
- `GET /api/dictionary/vocabularies/{vocabularyId}/srs-status`, `POST /api/dictionary/vocabularies/{vocabularyId}/srs` *(Auth)*
- `GET /api/dictionary/kanji`, `GET /api/dictionary/kanji/random`, `GET /api/dictionary/kanji/by-character/{character}`, `GET /api/dictionary/kanji/{kanjiId}`
- `POST /api/dictionary/kanji`, `PATCH /api/dictionary/kanji/{kanjiId}`, `DELETE /api/dictionary/kanji/{kanjiId}` *(Admin)*
- `POST /api/dictionary/kanji/{kanjiId}/bookmark/toggle` *(Auth)*
- `GET /api/dictionary/grammar`, `GET /api/dictionary/grammar/{grammarId}`
- `POST /api/dictionary/grammar`, `PATCH /api/dictionary/grammar/{grammarId}`, `DELETE /api/dictionary/grammar/{grammarId}` *(soft)*, `POST /api/dictionary/grammar/{grammarId}/restore` *(Admin)*

### Learning & SRS (`/api/learning`)
- `GET /api/learning/topics` — Paginated topics with lesson counts & user completion %
- `POST /api/learning/topics`, `PATCH /api/learning/topics/{topicId}`, `PATCH /api/learning/topics/{topicId}/publish`, `DELETE /api/learning/topics/{topicId}` *(Admin, draft-only delete)*
- `GET /api/learning/topics/{topicId}/lessons` — Ordered topic lessons with user progress
- `GET /api/learning/lessons/{lessonId}` — Lesson detail with ordered vocabulary/kanji items
- `PUT /api/learning/lessons/{lessonId}/progress` *(Auth)* — Upsert progress & unlock SRS cards
- `POST /api/learning/lessons`, `PATCH /api/learning/lessons/{lessonId}`, `PATCH /api/learning/lessons/{lessonId}/publish`, `DELETE /api/learning/lessons/{lessonId}` *(Admin, draft-only delete)*
- `POST /api/learning/lessons/{lessonId}/items`, `DELETE /api/learning/lessons/items/{lessonItemId}` *(Admin, auto-expands `KanjiComponents`)*
- `GET /api/learning/srs/due-summary` *(Auth)* — Global due counts
- `GET /api/learning/srs/sessions/global`, `/sessions/folder/{folderId}`, `/sessions/lesson/{lessonId}` *(Auth)*
- `GET /api/learning/srs/overview` *(Auth)* — 8-box distribution, accuracy, top-5 weak cards, 14-day trend
- `POST /api/learning/srs/cards/{cardId}/flashcard-complete`, `/review` *(Auth)* — Atomic 8-box Leitner update + `SRSReviewLogs`
- `GET /api/learning/minigames/vocabulary`, `POST /api/learning/minigames/sessions` *(Auth)*
- `GET /api/learning/knowledge/skills`, `POST /api/learning/knowledge/evidence/batch` *(Auth)*, `GET /api/learning/knowledge/profile` *(Auth)*, `GET /api/learning/knowledge/exams/{attemptId}` *(Auth)*
- `GET /api/learning/stats/me` *(Auth)* — Streak, XP, due count, 7-day breakdown
- `GET /api/learning/leaderboard` — SQL-aggregated quiz leaderboard

### Assessment (`/api/assessment`)
- `GET /api/assessment/quiz-modes` — Active quiz modes
- `GET /api/assessment/quizzes`, `GET /api/assessment/quizzes/{quizId}` (static or dynamic JSON-config questions)
- `POST /api/assessment/quizzes`, `PATCH /api/assessment/quizzes/{quizId}/visibility`, `DELETE /api/assessment/quizzes/{quizId}` *(Auth, detaches `Posts.QuizId` first)*
- `POST /api/assessment/quizzes/{quizId}/attempts`, `GET /api/assessment/quizzes/{quizId}/attempts` *(Auth, upserts `UserQuizStats`)*
- `GET /api/assessment/exams`, `GET /api/assessment/exams/{examId}` (`includeAnswers=false|true`)
- `POST /api/assessment/exams`, `PATCH /api/assessment/exams/{examId}`, `PATCH /api/assessment/exams/{examId}/visibility`, `DELETE /api/assessment/exams/{examId}` *(soft)*, `POST /api/assessment/exams/{examId}/restore` *(Auth)*
- `DELETE /api/assessment/exams/{examId}/permanent` *(Admin)*
- `POST /api/assessment/exams/{examId}/attempts` *(Auth, server-side JLPT grading)*, `GET /api/assessment/exams/attempts/me`, `GET /api/assessment/exams/attempts/{attemptId}` *(Auth)*

### Community (`/api/community`)
- `GET /api/community/posts`, `GET /api/community/posts/{postId}`
- `POST /api/community/posts`, `POST /api/community/posts/{postId}/like`, `DELETE /api/community/posts/{postId}` *(Auth)*
- `GET /api/community/posts/{postId}/comments`, `POST /api/community/posts/{postId}/comments` *(Auth, auto-notifies owners with real comment ID)*
- `POST /api/community/comments/{commentId}/like`, `DELETE /api/community/comments/{commentId}` *(Auth)*
- `GET /api/community/item-comments`, `POST /api/community/item-comments`, `DELETE /api/community/item-comments/{commentId}` *(Auth)*
- `GET /api/community/notifications`, `PATCH /api/community/notifications/{notificationId}/read`, `PATCH /api/community/notifications/read-all` *(Auth)*, `POST /api/community/notifications` *(Admin)*
