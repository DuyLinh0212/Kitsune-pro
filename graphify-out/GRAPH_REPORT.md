# Graph Report - Kitsune  (2026-12-19)

## Corpus Check
- 133 files · ~99,988 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 11 file(s) not represented in the graph (top: .example 4, (none) 2, .props 2)

## Summary
- 1105 nodes · 2140 edges · 67 communities (53 shown, 14 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 195 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- PostgreSQL Post-Data Indexes & FKs
- Engineering Rules & Governance
- Shared Pagination & JLPT Contracts
- REST API & Schema Architecture
- Postgres Persistence & DotEnv Loader
- Database Abstractions & Health
- Assessment Module Use Cases
- Identity Module Use Cases
- Learning Module Use Cases
- Community Module Use Cases
- Web Admin Package Manifest
- Web Admin Shell & Filters
- Web Admin API Client
- FastAPI AI Service Core
- Mobile App Dev Dependencies
- Expo Mobile App Configuration
- Web Admin TypeScript Config
- Backend Solution & Domain Projects
- Shared Domain Enums
- Mobile API Client & Types
- Admin SVG Icons & i18n Switcher
- Admin Shared Enums
- Mobile App Shell & Screens
- Mobile Shared Enums
- Mobile Navigation & SVG Icons
- Mobile Theme & Empty States
- Mobile TypeScript Config
- Monorepo Workspace Scripts
- Community Domain Entities
- Neon URI Resolver & Unit Tests
- Learning Module Project Graph
- API Global Exception Middleware
- Dictionary Domain Entities
- Assessment Exam Domain Entity
- Dictionary Module Project Graph
- Shared Result & Error Primitives
- Identity User Domain Entity
- Shared & Assessment Infra Projects
- Assessment Quiz Domain Entity
- Kanji Domain Entity
- Kitsune Horizontal Logo Brand
- Community Module Project Graph
- Vocabulary Domain Entity
- Identity Module Project Graph
- Learning Topic Domain Entity
- Mobile Runtime Dependencies
- Mobile LogoMark Brand Asset
- Frontend User JLPT Enum
- Admin LogoMark Brand Asset
- Admin Route Path Enum
- Mobile JLPT Level Enum
- Portable PostgreSQL Full Schema
- Supabase Raw Public Schema
- Backend xUnit Test Project
- Database Health State Enum
- Account Status Filter Enum
- Topic Publish Filter Enum
- PostgreSQL Pre-Data Schema
- Database Import Split Artifacts
- AI Service Package Metadata

## God Nodes (most connected - your core abstractions)
1. `PagedRequest` - 30 edges
2. `PagedResult` - 28 edges
3. `Users Table` - 26 edges
4. `useAdminI18n()` - 22 edges
5. `Kitsune Engineering & Agent Rules Index` - 22 edges
6. `Kitsune.Shared.Application.Pagination` - 17 edges
7. `compilerOptions` - 17 edges
8. `useMobileI18n()` - 16 edges
9. `Dictionary Bounded-Context Module` - 16 edges
10. `JlptLevel` - 15 edges

## Surprising Connections (you probably didn't know these)
- `Kitsune Visual Design System` --implements--> `Kitsune Warm Parchment & Vermilion Theme Palette Rule`  [INFERRED]
  docs/design/THEME.md → .agents/rules/02-ui-ux-and-theme.md
- `Standard AJAX Query Filtering & PagedResult<T>` --implements--> `Search, List Addition & AJAX Filtering Rule`  [INFERRED]
  docs/api/CONVENTIONS.md → .agents/rules/03-code-quality-and-api.md
- `Kitsune.Api (ASP.NET Core 10 Composition Root)` --implements--> `Backend Clean Architecture + Modular Monolith Rule`  [INFERRED]
  docs/architecture/OVERVIEW.md → .agents/rules/04-security-and-architecture.md
- `psycopg[binary] (>=3.2.0)` --conceptually_related_to--> `Kitsune-local (Local PostgreSQL 18)`  [INFERRED]
  ai-service/requirements.txt → docs/architecture/OVERVIEW.md
- `Kitsune.Web.Admin index.html Entrypoint` --implements--> `Kitsune.Web.Admin (React 19 + Vite FSD)`  [INFERRED]
  frontend/Kitsune.Web.Admin/index.html → docs/architecture/OVERVIEW.md

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Kitsune Four Execution Planes** — docs_architecture_overview_kitsune_api, docs_architecture_overview_web_user, docs_architecture_overview_web_admin, docs_architecture_overview_mobile_app, docs_architecture_overview_ai_service_plane [EXTRACTED 1.00]
- **Backend Modular Monolith Bounded Contexts** — docs_architecture_overview_identity_module, docs_architecture_overview_dictionary_module, docs_architecture_overview_learning_module, docs_architecture_overview_assessment_module, docs_architecture_overview_community_module [EXTRACTED 1.00]
- **Backend Shared BuildingBlocks** — docs_architecture_overview_shared_domain, docs_architecture_overview_shared_application, docs_architecture_overview_shared_infrastructure [EXTRACTED 1.00]
- **Database Migration & Deployment Environments** — docs_architecture_overview_supabase_source, docs_architecture_overview_db_local, docs_architecture_overview_db_staging, docs_architecture_overview_db_production [EXTRACTED 1.00]
- **PostgreSQL Schema Export & Restore Artifacts** — docs_database_schema_supabase_schema_raw_sql, docs_database_schema_portable_schema_sql, docs_database_schema_pre_data_sql, docs_database_schema_post_data_sql [EXTRACTED 1.00]
- **SRS & Learning Evidence Schema Group** — docs_database_schema_srs_cards, docs_database_schema_srs_review_logs, docs_database_schema_srs_card_lessons, docs_database_schema_learning_evidence, docs_database_schema_knowledge_skills, docs_database_schema_learning_knowledge_stats_view [INFERRED 0.85]
- **JLPT Exam Assessment Schema Group** — docs_database_schema_exams, docs_database_schema_exam_questions, docs_database_schema_exam_attempts, docs_database_schema_exam_attempt_answers [INFERRED 0.95]
- **Quiz Assessment Schema Group** — docs_database_schema_quiz_modes, docs_database_schema_quizzes, docs_database_schema_quiz_sources, docs_database_schema_quiz_questions, docs_database_schema_quiz_attempts, docs_database_schema_user_quiz_stats [INFERRED 0.95]
- **Kanji & Vocabulary Lexical Schema Group** — docs_database_schema_radical, docs_database_schema_kanji, docs_database_schema_kanji_structures, docs_database_schema_kanji_components, docs_database_schema_kanji_bookmarks, docs_database_schema_vocabularies [INFERRED 0.95]
- **Kitsune Warm Parchment Visual Design Token System** — docs_design_theme_visual_design_system, docs_design_theme_surface_tokens, docs_design_theme_border_tokens, docs_design_theme_accent_tokens, docs_design_theme_ink_tokens, docs_design_theme_chart_tokens, docs_design_theme_typography_stack, docs_design_theme_component_standards [EXTRACTED 1.00]
- **Kitsune Pre-Completion Engineering Governance** — agents_engineering_rules_index, agents_pre_completion_checklist, agents_rules_01_workflow_and_hygiene_changelog_rule, agents_rules_01_workflow_and_hygiene_system_feature_registry, agents_rules_02_ui_ux_and_theme_synchronized_i18n, agents_rules_03_code_quality_and_api_zero_fake_data, agents_rules_04_security_and_architecture_secret_protection [EXTRACTED 1.00]
- **AI Service Python Runtime Stack** — ai_service_readme_kitsune_ai_service, ai_service_requirements_fastapi, ai_service_requirements_uvicorn, ai_service_requirements_pydantic_settings, ai_service_requirements_psycopg [EXTRACTED 1.00]

## Communities (67 total, 14 thin omitted)

### Community 0 - "PostgreSQL Post-Data Indexes & FKs"
Cohesion: 0.05
Nodes (25): idx_comments_kanji, idx_comments_vocabulary, idx_exam_attempt_answers_attempt, idx_exam_attempts_exam, idx_exam_attempts_user, idx_exam_questions_exam, idx_exams_creator, idx_exams_public (+17 more)

### Community 1 - "Engineering Rules & Governance"
Cohesion: 0.05
Nodes (65): Project Redesign & Monorepo Skeleton Initialization (2026-12-19), Kitsune Engineering & Agent Rules Index, Mandatory Pre-Completion Checklist, Mandatory Changelog Updates Rule, System Feature Registry (.agents/SYSTEM_FEATURES.local.md), Targeted Verification Only Rule, Zero Leftover Temporary or Junk Files Rule, Custom SVG Icons Only Rule (+57 more)

### Community 2 - "Shared Pagination & JLPT Contracts"
Cohesion: 0.10
Nodes (25): PagedRequest, NormalizedPage, NormalizedPageSize, Offset, PagedResult, TotalPages, JlptLevel, All (+17 more)

### Community 3 - "REST API & Schema Architecture"
Cohesion: 0.08
Nodes (60): GET /api/assessment/exams, GET /api/assessment/quizzes, GET /api/community/posts, GET /api/dictionary/grammar, GET /api/dictionary/kanji, GET /api/dictionary/vocabularies, GET /api/identity/roles, GET /api/identity/users (+52 more)

### Community 4 - "Postgres Persistence & DotEnv Loader"
Cohesion: 0.06
Nodes (28): DotEnvLoader, AssessmentModuleDependencyInjection, DictionaryModuleDependencyInjection, IdentityModuleDependencyInjection, Kitsune.Api.Tests, Kitsune.Modules.Learning.Presentation, Kitsune.Modules.Learning.Infrastructure, Kitsune.Modules.Community.Application (+20 more)

### Community 5 - "Database Abstractions & Health"
Cohesion: 0.07
Nodes (16): DatabaseHealthSnapshot, IDatabaseConnectionFactory, IsConfigured, TargetEnvironment, ISystemHealthService, SystemOverviewMetrics, DatabaseHealthState, Degraded (+8 more)

### Community 6 - "Assessment Module Use Cases"
Cohesion: 0.11
Nodes (13): ExamSummaryDto, IAssessmentReadRepository, QuizSummaryDto, SearchExamsByFilterHandler, SearchExamsByFilterQuery, SearchQuizzesByFilterHandler, SearchQuizzesByFilterQuery, AssessmentVisibilityFilter (+5 more)

### Community 7 - "Identity Module Use Cases"
Cohesion: 0.11
Nodes (13): GetAllRolesHandler, IIdentityReadRepository, RoleSummaryDto, SearchUsersByFilterHandler, SearchUsersByFilterQuery, UserSummaryDto, AccountStatusFilter, Active (+5 more)

### Community 8 - "Learning Module Use Cases"
Cohesion: 0.10
Nodes (12): ILearningReadRepository, LearningTopicSummaryDto, SearchLearningTopicsByFilterHandler, SearchLearningTopicsByFilterQuery, TopicPublishFilter, All, Draft, Published (+4 more)

### Community 9 - "Community Module Use Cases"
Cohesion: 0.11
Nodes (11): CommunityPostSummaryDto, ICommunityReadRepository, SearchCommunityPostsByFilterHandler, SearchCommunityPostsByFilterQuery, PostSortOrder, MostLiked, Newest, CommunityModuleDependencyInjection (+3 more)

### Community 10 - "Web Admin Package Manifest"
Cohesion: 0.06
Nodes (29): dependencies, lottie-react, react, react-dom, react-router-dom, @tanstack/react-query, devDependencies, @types/react (+21 more)

### Community 11 - "Web Admin Shell & Filters"
Cohesion: 0.29
Nodes (18): App(), queryClient, AdminFilterBar(), AdminFilterBarProps, AdminPaginationBar(), AdminPaginationBarProps, AdminAssessmentsPage(), AdminCommunityPage() (+10 more)

### Community 12 - "Web Admin API Client"
Cohesion: 0.14
Nodes (21): AdminUserSummary, CommunityPostSummary, ExamSummary, getAdminOverviewMetrics(), GrammarPointSummary, KanjiSummary, LearningTopicSummary, PagedResult (+13 more)

### Community 13 - "FastAPI AI Service Core"
Cohesion: 0.13
Nodes (7): AiServiceEnvironment, AiServiceSettings, load_service_settings(), create_ai_application(), AiHealthResponse, get_ai_service_health(), ServiceHealthStatus

### Community 14 - "Mobile App Dev Dependencies"
Cohesion: 0.09
Nodes (21): devDependencies, @babel/core, @types/react, typescript, react, @types/react, typescript, main (+13 more)

### Community 15 - "Expo Mobile App Configuration"
Cohesion: 0.10
Nodes (19): backgroundColor, foregroundImage, adaptiveIcon, package, expo, android, icon, ios (+11 more)

### Community 16 - "Web Admin TypeScript Config"
Cohesion: 0.11
Nodes (18): compilerOptions, allowImportingTsExtensions, baseUrl, isolatedModules, jsx, lib, module, moduleDetection (+10 more)

### Community 17 - "Backend Solution & Domain Projects"
Cohesion: 0.17
Nodes (8): Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.NET.Sdk

### Community 18 - "Shared Domain Enums"
Cohesion: 0.12
Nodes (16): LanguageCode, English, Japanese, Vietnamese, QuizModeType, Listening, MultipleChoice, Writing (+8 more)

### Community 19 - "Mobile API Client & Types"
Cohesion: 0.24
Nodes (14): getMobileOverviewMetrics(), MobileKanjiItem, MobileOverviewMetrics, MobilePagedResult, MobilePostItem, MobileTopicItem, MobileVocabularyItem, searchMobileKanjiByFilter() (+6 more)

### Community 20 - "Admin SVG Icons & i18n Switcher"
Cohesion: 0.28
Nodes (14): getAdminSystemHealth(), AdminLanguageSwitcher(), LOCALE_LABELS, AssessmentPaperIcon(), CommunityForumIcon(), DashboardGridIcon(), DatabasePulseIcon(), DictionaryBookIcon() (+6 more)

### Community 21 - "Admin Shared Enums"
Cohesion: 0.18
Nodes (14): DictionaryCategory, Grammar, Kanji, Vocabulary, SupportedLocale, English, Japanese, Vietnamese (+6 more)

### Community 22 - "Mobile App Shell & Screens"
Cohesion: 0.36
Nodes (13): App(), KitsuneMobileShell(), styles, MobileLanguageBar(), CommunityScreen(), DictionaryScreen(), HomeScreen(), LearningScreen() (+5 more)

### Community 23 - "Mobile Shared Enums"
Cohesion: 0.20
Nodes (12): DictionaryCategory, Kanji, Vocabulary, MOBILE_API_ENDPOINTS, SupportedLocale, English, Japanese, Vietnamese (+4 more)

### Community 24 - "Mobile Navigation & SVG Icons"
Cohesion: 0.22
Nodes (13): MobileTabRoute, Community, Dictionary, Home, Learning, CommunityBubbleSvg(), DictionaryBookSvg(), HomeToriiSvg() (+5 more)

### Community 25 - "Mobile Theme & Empty States"
Cohesion: 0.20
Nodes (9): LOCALES, styles, KITSUNE_THEME, styles, EmptyTraySvg(), LoadingFoxProps, styles, lottie-react-native (+1 more)

### Community 26 - "Mobile TypeScript Config"
Cohesion: 0.14
Nodes (13): compilerOptions, allowSyntheticDefaultImports, baseUrl, jsx, module, moduleResolution, noEmit, paths (+5 more)

### Community 27 - "Monorepo Workspace Scripts"
Cohesion: 0.14
Nodes (13): description, name, private, scripts, build, build:backend, build:web-admin, build:web-user (+5 more)

### Community 28 - "Community Domain Entities"
Cohesion: 0.15
Nodes (11): Entity, Id, CommunityPost, Content, CreatedAt, LikesCount, Title, UserId (+3 more)

### Community 30 - "Learning Module Project Graph"
Cohesion: 0.18
Nodes (8): Microsoft.NET.Sdk, Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql, Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.AspNetCore.OpenApi, Scalar.AspNetCore, Microsoft.NET.Sdk.Web

### Community 32 - "Dictionary Domain Entities"
Cohesion: 0.17
Nodes (11): DictionaryCategory, Grammar, Kanji, Vocabulary, GrammarPointEntry, Explanation, JlptLevel, Meaning (+3 more)

### Community 33 - "Assessment Exam Domain Entity"
Cohesion: 0.18
Nodes (9): ExamDefinition, CreatedAt, CreatorId, Description, IsPublic, JlptLevel, TimeLimitInSeconds, Title (+1 more)

### Community 34 - "Dictionary Module Project Graph"
Cohesion: 0.20
Nodes (6): Microsoft.NET.Sdk, Microsoft.NET.Sdk, Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql, Microsoft.NET.Sdk, Microsoft.NET.Sdk

### Community 35 - "Shared Result & Error Primitives"
Cohesion: 0.24
Nodes (7): Error, Result, Error, IsFailure, IsSuccess, Value, Kitsune.Shared.Domain.Primitives

### Community 36 - "Identity User Domain Entity"
Cohesion: 0.22
Nodes (8): UserAccount, AvatarUrl, CreatedAt, Email, FullName, IsActive, IsVerified, Username

### Community 37 - "Shared & Assessment Infra Projects"
Cohesion: 0.22
Nodes (7): Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql, Microsoft.NET.Sdk, Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql, Microsoft.NET.Sdk, Microsoft.Extensions.Configuration.Abstractions

### Community 38 - "Assessment Quiz Domain Entity"
Cohesion: 0.22
Nodes (8): QuizDefinition, CreatedAt, CreatorId, Description, IsPublic, QuizModeId, TimeLimitInSeconds, Title

### Community 39 - "Kanji Domain Entity"
Cohesion: 0.22
Nodes (9): KanjiEntry, AmHanViet, Character, JlptLevel, Kunyomi, Meaning, Onyomi, RadicalId (+1 more)

### Community 40 - "Kitsune Horizontal Logo Brand"
Cohesion: 0.50
Nodes (9): Kitsune Japanese Learning Brand Identity for Vietnamese Learners, Kitsune Admin Horizontal Logo Lockup (Logo.png), Kitsune Orange Fox Mascot Illustration, Indigo Blue Neckerchief Accent, KITSUNE Dark Brown Sans-Serif Wordmark, Horizontal Orange Accent Underline Bar, Bold Uppercase Sans-Serif Logo Typography, HỌC TIẾNG NHẬT Vietnamese Tagline (+1 more)

### Community 41 - "Community Module Project Graph"
Cohesion: 0.25
Nodes (5): Microsoft.NET.Sdk, Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql, Microsoft.NET.Sdk, Microsoft.NET.Sdk

### Community 42 - "Vocabulary Domain Entity"
Cohesion: 0.25
Nodes (7): VocabularyEntry, CreatedAt, FolderId, LanguageId, Meaning, Pronunciation, Word

### Community 43 - "Identity Module Project Graph"
Cohesion: 0.25
Nodes (5): Microsoft.NET.Sdk, Microsoft.Extensions.DependencyInjection.Abstractions, Npgsql, Microsoft.NET.Sdk, Microsoft.NET.Sdk

### Community 44 - "Learning Topic Domain Entity"
Cohesion: 0.25
Nodes (7): LearningTopic, CreatedAt, Description, ImageUrl, IsPublished, JlptLevel, Title

### Community 45 - "Mobile Runtime Dependencies"
Cohesion: 0.25
Nodes (8): dependencies, expo, expo-status-bar, lottie-react-native, react, react-native, react-native-safe-area-context, react-native-svg

### Community 46 - "Mobile LogoMark Brand Asset"
Cohesion: 0.48
Nodes (7): Kitsune LogoMark Brand Asset, Clean 2D Cel-Shaded Mascot Illustration Style, Kitsune Fox Mascot Bust, Welcoming Approachable Mascot Persona, Navy Blue Tied Neckerchief, Kitsune App Visual Brand Identity, Warm Fox Orange and Cream Palette

### Community 47 - "Frontend User JLPT Enum"
Cohesion: 0.29
Nodes (7): JlptLevel, All, N1, N2, N3, N4, N5

### Community 48 - "Admin LogoMark Brand Asset"
Cohesion: 0.48
Nodes (7): Kitsune Web Admin Visual Identity, Kitsune Admin LogoMark, Cel-Shaded Vector Mascot Style, Kitsune Fox Mascot Bust Portrait, Deep Navy Blue Neckerchief Accent, Transparent Curved Bust Silhouette, Warm Kitsune Orange & Cream Palette

### Community 49 - "Admin Route Path Enum"
Cohesion: 0.29
Nodes (7): AdminRoutePath, Assessments, Community, Dashboard, Dictionary, Learning, Users

### Community 50 - "Mobile JLPT Level Enum"
Cohesion: 0.29
Nodes (7): JlptLevel, All, N1, N2, N3, N4, N5

### Community 53 - "Backend xUnit Test Project"
Cohesion: 0.40
Nodes (4): Microsoft.NET.Sdk, Microsoft.NET.Test.Sdk, xunit, xunit.runner.visualstudio

### Community 54 - "Database Health State Enum"
Cohesion: 0.40
Nodes (5): DatabaseHealthSnapshot, DatabaseHealthState, Degraded, Healthy, Unconfigured

### Community 55 - "Account Status Filter Enum"
Cohesion: 0.50
Nodes (4): AccountStatusFilter, Active, All, Inactive

### Community 56 - "Topic Publish Filter Enum"
Cohesion: 0.50
Nodes (4): TopicPublishFilter, All, Draft, Published

## Knowledge Gaps
- **335 isolated node(s):** `kitsune-ai-service`, `IsConfigured`, `TargetEnvironment`, `Microsoft.NET.Sdk`, `NormalizedPage` (+330 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 435 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **14 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `PagedRequest` connect `Shared Pagination & JLPT Contracts` to `Postgres Persistence & DotEnv Loader`, `Assessment Module Use Cases`, `Identity Module Use Cases`, `Learning Module Use Cases`, `Community Module Use Cases`, `Neon URI Resolver & Unit Tests`?**
  _High betweenness centrality (0.034) - this node is a cross-community bridge._
- **Why does `Kitsune.Shared.Domain.Primitives` connect `Shared Result & Error Primitives` to `Dictionary Domain Entities`, `Assessment Exam Domain Entity`, `Identity Module Use Cases`, `Learning Module Use Cases`, `Community Module Use Cases`?**
  _High betweenness centrality (0.023) - this node is a cross-community bridge._
- **Why does `Kitsune.Shared.Application.Pagination` connect `Postgres Persistence & DotEnv Loader` to `Shared Pagination & JLPT Contracts`, `Assessment Module Use Cases`, `Identity Module Use Cases`, `Learning Module Use Cases`, `Community Module Use Cases`?**
  _High betweenness centrality (0.020) - this node is a cross-community bridge._
- **Are the 9 inferred relationships involving `PagedRequest` (e.g. with `.SearchExamsByFilterAsync()` and `.SearchQuizzesByFilterAsync()`) actually correct?**
  _`PagedRequest` has 9 INFERRED edges - model-reasoned connections that need verification._
- **Are the 25 inferred relationships involving `Users Table` (e.g. with `GET /api/identity/users` and `Comments Table`) actually correct?**
  _`Users Table` has 25 INFERRED edges - model-reasoned connections that need verification._
- **What connects `kitsune-ai-service`, `IsConfigured`, `TargetEnvironment` to the rest of the system?**
  _335 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `PostgreSQL Post-Data Indexes & FKs` be split into smaller, more focused modules?**
  _Cohesion score 0.05004389815627744 - nodes in this community are weakly interconnected._