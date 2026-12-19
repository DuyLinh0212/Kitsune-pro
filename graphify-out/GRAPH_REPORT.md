# Graph Report - Kitsune  (2026-12-19)

## Corpus Check
- 114 files · ~100,370 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 11 file(s) not represented in the graph (top: .example 4, (none) 2, .props 2)

## Summary
- 1017 nodes · 1904 edges · 64 communities (43 shown, 21 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 172 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- frontend/Kitsune.App
- infrastructure/database
- backend/Kitsune.Application
- docs/database
- backend/Kitsune.Application
- backend/Kitsune.Application
- frontend/Kitsune.Web.Admin
- frontend/Kitsune.App
- backend/Kitsune.Application
- .agents/rules
- backend/Kitsune.Application
- backend/Kitsune.Domain
- ai-service/app
- frontend/Kitsune.Web.Admin
- backend/Kitsune.Infrastructure
- frontend/Kitsune.Web.Admin
- backend/Kitsune.Infrastructure
- frontend/Kitsune.App
- package.json
- frontend/Kitsune.Web.Admin
- frontend/Kitsune.Web.Admin
- frontend/Kitsune.Web.Admin
- frontend/Kitsune.Web.Admin
- backend/Kitsune.Application
- backend/Kitsune.Infrastructure
- frontend/Kitsune.App
- backend/Kitsune.Infrastructure
- backend/Kitsune.Api
- backend/Kitsune.Api
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- backend/Kitsune.Api
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- frontend/Kitsune.Web.Admin
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- backend/Kitsune.Domain
- backend/Kitsune.Infrastructure
- infrastructure/README.md
- frontend/Kitsune.App
- frontend/Kitsune.Web.Admin
- frontend/Kitsune.Web.Admin
- infrastructure/database
- infrastructure/database
- ai-service/requirements.txt
- backend/Kitsune.Api
- backend/Kitsune.Api
- frontend/Kitsune.Web.Admin
- infrastructure/database
- docs/api
- docs/database
- docs/api
- docs/api
- ai-service/pyproject.toml

## God Nodes (most connected - your core abstractions)
1. `PagedRequest` - 30 edges
2. `PagedResult` - 28 edges
3. `Users Table` - 25 edges
4. `useAdminI18n()` - 22 edges
5. `Kitsune.Domain.Enums` - 18 edges
6. `Kitsune.Application.Common.Pagination` - 17 edges
7. `compilerOptions` - 17 edges
8. `Kitsune Engineering & Agent Rules Index` - 17 edges
9. `useMobileI18n()` - 16 edges
10. `JlptLevel` - 15 edges

## Surprising Connections (you probably didn't know these)
- `Kitsune Visual Design System` --implements--> `Kitsune Warm Parchment & Vermilion Theme Palette Rule`  [INFERRED]
  docs/design/THEME.md → .agents/rules/02-ui-ux-and-theme.md
- `Kitsune Engineering & Agent Rules Index` --references--> `Search, List Addition & AJAX Filtering Rule`  [EXTRACTED]
  AGENTS.md → .agents/rules/03-code-quality-and-api.md
- `Standard AJAX Query Filtering & PagedResult<T>` --implements--> `Search, List Addition & AJAX Filtering Rule`  [INFERRED]
  docs/api/CONVENTIONS.md → .agents/rules/03-code-quality-and-api.md
- `Kitsune Engineering & Agent Rules Index` --references--> `Mandatory Changelog Updates Rule`  [EXTRACTED]
  AGENTS.md → .agents/rules/01-workflow-and-hygiene.md
- `Kitsune Engineering & Agent Rules Index` --references--> `System Feature Registry (.agents/SYSTEM_FEATURES.local.md)`  [EXTRACTED]
  AGENTS.md → .agents/rules/01-workflow-and-hygiene.md

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **AI Service Python Runtime Stack** — ai_service_readme_kitsune_ai_service, ai_service_requirements_fastapi, ai_service_requirements_uvicorn, ai_service_requirements_pydantic_settings, ai_service_requirements_psycopg [EXTRACTED 1.00]
- **PostgreSQL Schema Export & Restore Artifacts** — docs_database_schema_supabase_schema_raw_sql, docs_database_schema_portable_schema_sql, docs_database_schema_pre_data_sql, docs_database_schema_post_data_sql [EXTRACTED 1.00]
- **Kitsune Pre-Completion Engineering Governance** — agents_engineering_rules_index, agents_pre_completion_checklist, agents_rules_01_workflow_and_hygiene_changelog_rule, agents_rules_01_workflow_and_hygiene_system_feature_registry, agents_rules_02_ui_ux_and_theme_synchronized_i18n, agents_rules_03_code_quality_and_api_zero_fake_data [EXTRACTED 1.00]
- **Kitsune Warm Parchment Visual Design Token System** — docs_design_theme_visual_design_system, docs_design_theme_surface_tokens, docs_design_theme_border_tokens, docs_design_theme_accent_tokens, docs_design_theme_ink_tokens, docs_design_theme_chart_tokens, docs_design_theme_typography_stack, docs_design_theme_component_standards [EXTRACTED 1.00]
- **SRS & Learning Evidence Schema Group** — docs_database_schema_srs_cards, docs_database_schema_srs_review_logs, docs_database_schema_srs_card_lessons, docs_database_schema_learning_evidence, docs_database_schema_knowledge_skills, docs_database_schema_learning_knowledge_stats_view [INFERRED 0.85]
- **JLPT Exam Assessment Schema Group** — docs_database_schema_exams, docs_database_schema_exam_questions, docs_database_schema_exam_attempts, docs_database_schema_exam_attempt_answers [INFERRED 0.95]
- **Kanji & Vocabulary Lexical Schema Group** — docs_database_schema_radical, docs_database_schema_kanji, docs_database_schema_kanji_structures, docs_database_schema_kanji_components, docs_database_schema_kanji_bookmarks, docs_database_schema_vocabularies [INFERRED 0.95]
- **Quiz Assessment Schema Group** — docs_database_schema_quiz_modes, docs_database_schema_quizzes, docs_database_schema_quiz_sources, docs_database_schema_quiz_questions, docs_database_schema_quiz_attempts, docs_database_schema_user_quiz_stats [INFERRED 0.95]

## Communities (64 total, 21 thin omitted)

### Community 0 - "frontend/Kitsune.App"
Cohesion: 0.06
Nodes (67): App(), KitsuneMobileShell(), styles, getMobileOverviewMetrics(), MobileKanjiItem, MobileOverviewMetrics, MobilePagedResult, MobilePostItem (+59 more)

### Community 1 - "infrastructure/database"
Cohesion: 0.05
Nodes (25): idx_comments_kanji, idx_comments_vocabulary, idx_exam_attempt_answers_attempt, idx_exam_attempts_exam, idx_exam_attempts_user, idx_exam_questions_exam, idx_exams_creator, idx_exams_public (+17 more)

### Community 2 - "backend/Kitsune.Application"
Cohesion: 0.09
Nodes (26): DictionaryEndpoints, PagedRequest, NormalizedPage, NormalizedPageSize, Offset, PagedResult, TotalPages, ApplicationDependencyInjection (+18 more)

### Community 3 - "docs/database"
Cohesion: 0.06
Nodes (56): Search, List Addition & AJAX Filtering Rule, GET /api/assessment/exams, GET /api/assessment/quizzes, GET /api/community/posts, GET /api/dictionary/grammar, GET /api/dictionary/kanji, GET /api/dictionary/vocabularies, GET /api/identity/roles (+48 more)

### Community 4 - "backend/Kitsune.Application"
Cohesion: 0.12
Nodes (13): AssessmentEndpoints, ExamSummaryDto, IAssessmentReadRepository, QuizSummaryDto, SearchExamsByFilterHandler, SearchExamsByFilterQuery, SearchQuizzesByFilterHandler, SearchQuizzesByFilterQuery (+5 more)

### Community 5 - "backend/Kitsune.Application"
Cohesion: 0.12
Nodes (12): IdentityEndpoints, GetAllRolesHandler, IIdentityReadRepository, RoleSummaryDto, SearchUsersByFilterHandler, SearchUsersByFilterQuery, UserSummaryDto, AccountStatusFilter (+4 more)

### Community 6 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.06
Nodes (29): dependencies, lottie-react, react, react-dom, react-router-dom, @tanstack/react-query, devDependencies, @types/react (+21 more)

### Community 7 - "frontend/Kitsune.App"
Cohesion: 0.06
Nodes (30): dependencies, expo, expo-status-bar, lottie-react-native, react, react-native, react-native-safe-area-context, react-native-svg (+22 more)

### Community 8 - "backend/Kitsune.Application"
Cohesion: 0.12
Nodes (10): LearningEndpoints, ILearningReadRepository, LearningTopicSummaryDto, SearchLearningTopicsByFilterHandler, SearchLearningTopicsByFilterQuery, TopicPublishFilter, All, Draft (+2 more)

### Community 9 - ".agents/rules"
Cohesion: 0.09
Nodes (28): Kitsune Engineering & Agent Rules Index, Mandatory Pre-Completion Checklist, Mandatory Changelog Updates Rule, System Feature Registry (.agents/SYSTEM_FEATURES.local.md), Targeted Verification Only Rule, Zero Leftover Temporary or Junk Files Rule, Custom SVG Icons Only Rule, LoadingFox Indicator Rule (happy-fox.json) (+20 more)

### Community 10 - "backend/Kitsune.Application"
Cohesion: 0.13
Nodes (9): CommunityEndpoints, CommunityPostSummaryDto, ICommunityReadRepository, SearchCommunityPostsByFilterHandler, SearchCommunityPostsByFilterQuery, PostSortOrder, MostLiked, Newest (+1 more)

### Community 11 - "backend/Kitsune.Domain"
Cohesion: 0.08
Nodes (24): DatabaseHealthState, Degraded, Healthy, Unconfigured, DictionaryCategory, Grammar, Kanji, Vocabulary (+16 more)

### Community 12 - "ai-service/app"
Cohesion: 0.13
Nodes (7): AiServiceEnvironment, AiServiceSettings, load_service_settings(), create_ai_application(), AiHealthResponse, get_ai_service_health(), ServiceHealthStatus

### Community 13 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.26
Nodes (18): searchAdminExamsByFilter(), searchAdminPostsByFilter(), searchAdminTopicsByFilter(), searchUsersByFilter(), AdminFilterBar(), AdminFilterBarProps, AdminPaginationBar(), AdminPaginationBarProps (+10 more)

### Community 14 - "backend/Kitsune.Infrastructure"
Cohesion: 0.17
Nodes (11): Kitsune.Infrastructure.Modules.Learning, Kitsune.Application.Modules.Identity, Kitsune.Infrastructure.Modules.Identity, Kitsune.Infrastructure.Modules.Community, Kitsune.Infrastructure.Modules.Assessment, Kitsune.Infrastructure.Modules.Dictionary, Kitsune.Api.Endpoints, Kitsune.Application.Common.Interfaces (+3 more)

### Community 15 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.10
Nodes (20): AccountStatusFilter, Active, All, Inactive, ADMIN_API_ENDPOINTS, AdminRoutePath, Assessments, Community (+12 more)

### Community 16 - "backend/Kitsune.Infrastructure"
Cohesion: 0.14
Nodes (19): Kitsune.Api, Kitsune.Application, Microsoft.Extensions.DependencyInjection.Abstractions, Microsoft.NET.Sdk, Kitsune.Domain, Microsoft.NET.Sdk, Kitsune.Infrastructure, Microsoft.Extensions.DependencyInjection.Abstractions (+11 more)

### Community 17 - "frontend/Kitsune.App"
Cohesion: 0.10
Nodes (19): backgroundColor, foregroundImage, adaptiveIcon, package, expo, android, icon, ios (+11 more)

### Community 18 - "package.json"
Cohesion: 0.10
Nodes (18): dependencies, @neon/config, @neon/env, description, name, private, scripts, build (+10 more)

### Community 19 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.18
Nodes (15): App(), queryClient, getAdminOverviewMetrics(), DashboardPage(), SupportedLocale, English, Japanese, Vietnamese (+7 more)

### Community 20 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.11
Nodes (18): compilerOptions, allowImportingTsExtensions, baseUrl, isolatedModules, jsx, lib, module, moduleDetection (+10 more)

### Community 21 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.18
Nodes (15): AdminUserSummary, CommunityPostSummary, ExamSummary, GrammarPointSummary, KanjiSummary, LearningTopicSummary, PagedResult, searchAdminGrammarByFilter() (+7 more)

### Community 22 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.28
Nodes (14): getAdminSystemHealth(), AdminLanguageSwitcher(), LOCALE_LABELS, AssessmentPaperIcon(), CommunityForumIcon(), DashboardGridIcon(), DatabasePulseIcon(), DictionaryBookIcon() (+6 more)

### Community 24 - "backend/Kitsune.Infrastructure"
Cohesion: 0.16
Nodes (8): IDatabaseConnectionFactory, IsConfigured, TargetEnvironment, InfrastructureDependencyInjection, NpgsqlConnectionFactory, IsConfigured, TargetEnvironment, PostgresSystemHealthService

### Community 25 - "frontend/Kitsune.App"
Cohesion: 0.14
Nodes (13): compilerOptions, allowSyntheticDefaultImports, baseUrl, jsx, module, moduleResolution, noEmit, paths (+5 more)

### Community 27 - "backend/Kitsune.Api"
Cohesion: 0.36
Nodes (4): Kitsune.Api.Endpoints.Modules, Kitsune.Domain.Enums, Kitsune.Application.Modules.Community, Kitsune.Application.Common.Pagination

### Community 29 - "backend/Kitsune.Domain"
Cohesion: 0.18
Nodes (9): ExamDefinition, CreatedAt, CreatorId, Description, IsPublic, JlptLevel, TimeLimitInSeconds, Title (+1 more)

### Community 30 - "backend/Kitsune.Domain"
Cohesion: 0.20
Nodes (8): CommunityPost, Content, CreatedAt, LikesCount, Title, UserId, Kitsune.Domain.Modules.Community, Kitsune.Domain.Common

### Community 31 - "backend/Kitsune.Domain"
Cohesion: 0.22
Nodes (8): UserAccount, AvatarUrl, CreatedAt, Email, FullName, IsActive, IsVerified, Username

### Community 32 - "backend/Kitsune.Domain"
Cohesion: 0.20
Nodes (8): LearningTopic, CreatedAt, Description, ImageUrl, IsPublished, JlptLevel, Title, Kitsune.Domain.Modules.Learning

### Community 34 - "backend/Kitsune.Domain"
Cohesion: 0.28
Nodes (6): Error, Result, Error, IsFailure, IsSuccess, Value

### Community 35 - "backend/Kitsune.Domain"
Cohesion: 0.22
Nodes (8): QuizDefinition, CreatedAt, CreatorId, Description, IsPublic, QuizModeId, TimeLimitInSeconds, Title

### Community 36 - "backend/Kitsune.Domain"
Cohesion: 0.22
Nodes (9): KanjiEntry, AmHanViet, Character, JlptLevel, Kunyomi, Meaning, Onyomi, RadicalId (+1 more)

### Community 37 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.50
Nodes (9): Kitsune Japanese Learning Brand Identity for Vietnamese Learners, Kitsune Admin Horizontal Logo Lockup (Logo.png), Kitsune Orange Fox Mascot Illustration, Indigo Blue Neckerchief Accent, KITSUNE Dark Brown Sans-Serif Wordmark, Horizontal Orange Accent Underline Bar, Bold Uppercase Sans-Serif Logo Typography, HỌC TIẾNG NHẬT Vietnamese Tagline (+1 more)

### Community 38 - "backend/Kitsune.Domain"
Cohesion: 0.25
Nodes (6): Entity, Id, RoleDefinition, Description, RoleName, Kitsune.Domain.Modules.Identity

### Community 39 - "backend/Kitsune.Domain"
Cohesion: 0.25
Nodes (7): GrammarPointEntry, Explanation, JlptLevel, Meaning, Structure, Title, Kitsune.Domain.Modules.Dictionary

### Community 40 - "backend/Kitsune.Domain"
Cohesion: 0.25
Nodes (7): VocabularyEntry, CreatedAt, FolderId, LanguageId, Meaning, Pronunciation, Word

### Community 42 - "infrastructure/README.md"
Cohesion: 0.38
Nodes (7): kitsune-portable-schema.sql Artifact, supabase-schema-raw.sql Artifact, Docker Volume kitsune_pgdata, Docker Compose kitsune-postgres Service (postgres:17-alpine), Infrastructure Database Targets, Kitsune Infrastructure Overview, Infrastructure Schema & Dump Artifacts

### Community 43 - "frontend/Kitsune.App"
Cohesion: 0.48
Nodes (7): Kitsune LogoMark Brand Asset, Clean 2D Cel-Shaded Mascot Illustration Style, Kitsune Fox Mascot Bust, Welcoming Approachable Mascot Persona, Navy Blue Tied Neckerchief, Kitsune App Visual Brand Identity, Warm Fox Orange and Cream Palette

### Community 44 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.48
Nodes (7): Kitsune Web Admin Visual Identity, Kitsune Admin LogoMark, Cel-Shaded Vector Mascot Style, Kitsune Fox Mascot Bust Portrait, Deep Navy Blue Neckerchief Accent, Transparent Curved Bust Silhouette, Warm Kitsune Orange & Cream Palette

### Community 45 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.29
Nodes (7): JlptLevel, All, N1, N2, N3, N4, N5

### Community 48 - "ai-service/requirements.txt"
Cohesion: 0.40
Nodes (5): Kitsune AI Service (Python FastAPI), fastapi (>=0.115.0), psycopg[binary] (>=3.2.0), pydantic-settings (>=2.6.0), uvicorn[standard] (>=0.32.0)

### Community 51 - "frontend/Kitsune.Web.Admin"
Cohesion: 0.40
Nodes (5): DatabaseHealthSnapshot, DatabaseHealthState, Degraded, Healthy, Unconfigured

## Knowledge Gaps
- **332 isolated node(s):** `kitsune-ai-service`, `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore`, `Microsoft.NET.Sdk.Web`, `IsConfigured` (+327 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 427 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **21 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Kitsune.Domain.Enums` connect `backend/Kitsune.Api` to `backend/Kitsune.Application`, `backend/Kitsune.Application`, `backend/Kitsune.Application`, `backend/Kitsune.Infrastructure`, `backend/Kitsune.Domain`, `backend/Kitsune.Infrastructure`, `backend/Kitsune.Application`?**
  _High betweenness centrality (0.025) - this node is a cross-community bridge._
- **Why does `Kitsune.Api.Endpoints.Modules` connect `backend/Kitsune.Api` to `backend/Kitsune.Api`?**
  _High betweenness centrality (0.021) - this node is a cross-community bridge._
- **Why does `PagedRequest` connect `backend/Kitsune.Application` to `backend/Kitsune.Application`, `backend/Kitsune.Application`, `backend/Kitsune.Application`, `backend/Kitsune.Application`, `backend/Kitsune.Infrastructure`?**
  _High betweenness centrality (0.021) - this node is a cross-community bridge._
- **Are the 9 inferred relationships involving `PagedRequest` (e.g. with `.SearchExamsByFilterAsync()` and `.SearchQuizzesByFilterAsync()`) actually correct?**
  _`PagedRequest` has 9 INFERRED edges - model-reasoned connections that need verification._
- **Are the 25 inferred relationships involving `Users Table` (e.g. with `GET /api/identity/users` and `Comments Table`) actually correct?**
  _`Users Table` has 25 INFERRED edges - model-reasoned connections that need verification._
- **What connects `kitsune-ai-service`, `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore` to the rest of the system?**
  _332 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `frontend/Kitsune.App` be split into smaller, more focused modules?**
  _Cohesion score 0.061122538936232734 - nodes in this community are weakly interconnected._