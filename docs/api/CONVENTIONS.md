# Kitsune API & Coding Conventions

## Naming Convention (Verb + Object + Context)
All API handlers, application queries/commands, and frontend service functions follow **Verb + Object + Context**:
- `getSystemOverviewMetrics()`
- `searchVocabulariesByFilter()`
- `searchKanjiByJlptLevel()`
- `searchGrammarPointsByFilter()`
- `getLearningTopicsByFilter()`
- `searchExamsByFilter()`
- `searchCommunityPostsByFilter()`
- `searchUsersByRoleAndStatus()`

## Standard Query Filtering (AJAX)
Every collection endpoint supports query string filters and returns a typed `PagedResult<T>`:
- `keyword`: Free-text filter
- `jlptLevel`: Enum (`N5 = 5` .. `N1 = 1`)
- `page`: 1-based page number (default `1`)
- `pageSize`: Bounded page size (default `12`, max `50`)

## Error Responses
All errors conform to RFC 9457 `ProblemDetails` without exposing stack traces, SQL fragments, or internal secrets.

## Endpoint Map (Skeleton)
- `GET /api/system/health` — Live PostgreSQL connectivity check
- `GET /api/system/overview` — Live entity counts across core tables
- `GET /api/dictionary/vocabularies` — Filterable paginated vocabulary lookup
- `GET /api/dictionary/kanji` — Filterable paginated Kanji lookup
- `GET /api/dictionary/grammar` — Filterable paginated grammar lookup
- `GET /api/learning/topics` — Filterable learning topics & lesson counts
- `GET /api/assessment/exams` — Filterable JLPT exam listing
- `GET /api/assessment/quizzes` — Filterable quiz listing
- `GET /api/community/posts` — Filterable community posts feed
- `GET /api/identity/users` — Filterable admin user directory
- `GET /api/identity/roles` — Role catalog
