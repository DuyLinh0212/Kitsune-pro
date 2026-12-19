# Graph Report - Kitsune  (2026-12-19)

## Corpus Check
- 134 files · ~130,723 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 11 file(s) not represented in the graph (top: .example 4, (none) 2, .props 2)

## Summary
- 1998 nodes · 5959 edges · 112 communities (87 shown, 25 thin omitted)
- Extraction: 89% EXTRACTED · 11% INFERRED · 0% AMBIGUOUS · INFERRED: 651 edges (avg confidence: 0.83)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `0df2751f`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- MobileScreens.tsx
- kitsune-post-data.sql
- PagedResult
- CancellationToken
- AssessmentApplicationService
- IdentityModels.cs
- Kitsune.Web.Admin/package.json
- Kitsune.App/package.json
- LearningReadRepository
- Kitsune Visual Design System & Theme Tokens
- CommunityApplicationService
- SrsRating
- health.py
- AdminContentPages.tsx
- Kitsune.Infrastructure/DependencyInjection.cs
- AdminRoutePath
- Kitsune.Infrastructure
- expo
- scripts
- Kitsune.Web.Admin/src/shared/i18n/I18nContext.tsx
- compilerOptions
- adminApi.ts
- AdminShell.tsx
- .OpenConnectionAsync
- .AddInfrastructureLayer
- compilerOptions
- HttpContextCurrentUserAccessor
- Kitsune.Domain.Enums
- Program.cs
- ExamDefinition
- Kitsune.Domain.Common
- Entity
- LearningTopic
- DictionaryApplicationService
- Result
- ICurrentUserAccessor
- KanjiEntry
- Kitsune Admin Horizontal Logo Lockup (Logo.png)
- Public Tables & Columns
- VocabularyEntry
- CancellationToken
- MigratedDomainAndSecurityTests.cs
- Kitsune Infrastructure
- Kitsune LogoMark Brand Asset
- Kitsune Admin LogoMark
- JlptLevel
- kitsune-portable-schema.sql
- supabase-schema-raw.sql
- Kitsune AI Service
- DotEnvLoader
- UI, UX, Theme & Localization Rules
- AuthApplicationService
- kitsune-pre-data.sql
- DictionaryReadRepository
- VocabularyFolderRepository
- LearningModels.cs
- NpgsqlCommandExtensions
- kitsune-ai-service
- DictionaryModels.cs
- CancellationToken
- LearningWriteRepository
- SrsRepository
- AssessmentWriteRepository
- UserProfileDto
- AssessmentReadRepository
- AssessmentModels.cs
- IAssessmentReadRepository
- MinigameType
- IdentityReadRepository
- IdentityAdminService
- ILearningReadRepository
- ExamQuestionType
- BottomTabBar.tsx
- KitsuneEnums.cs
- Kitsune.App/src/app/App.tsx
- Kitsune.App/src/shared/i18n/I18nContext.tsx
- .ApplySrsReviewTransitionAsync
- Complete REST Endpoint Catalog
- MobileLanguageBar.tsx
- [2026-12-19] Full Backend API Migration (Supabase -> ASP.NET Core 10 + Direct PostgreSQL/Neon)
- LearningTopicSummaryDto
- Kitsune.Web.Admin/src/app/App.tsx
- .ToDatabaseValue
- .GradeExamSubmission
- SearchExamsByFilterQuery
- KnowledgeNodeStatus
- dependencies
- JlptLevel
- JlptLevel
- GlobalSearchEntityKind
- LanguageCode
- PasswordHashService
- DictionaryCategory
- LearningEvidenceSourceType
- QuizModeType
- TopicPublishFilter
- Kitsune System Architecture
- Kitsune Live PostgreSQL Database Schema
- AccountStatusFilter
- Kitsune — Japanese Learning Platform
- Docker Volume kitsune_pgdata
- fastapi (>=0.115.0)
- uvicorn[standard] (>=0.32.0)
- Kitsune.Web.Admin index.html Entrypoint

## God Nodes (most connected - your core abstractions)
1. `Result` - 100 edges
2. `DictionaryApplicationService` - 79 edges
3. `ICurrentUserAccessor` - 76 edges
4. `LearningApplicationService` - 63 edges
5. `DictionaryEndpoints` - 44 edges
6. `Public Tables & Columns` - 43 edges
7. `AssessmentApplicationService` - 42 edges
8. `PagedResult` - 38 edges
9. `LearningEndpoints` - 36 edges
10. `CommunityApplicationService` - 36 edges

## Surprising Connections (you probably didn't know these)
- `Error Responses` --references--> `ApiResultMapper`  [INFERRED]
  docs/api/CONVENTIONS.md → backend/Kitsune.Api/Endpoints/ApiResultMapper.cs
- `1. High-Level Topology` --references--> `PagedRequest`  [INFERRED]
  docs/architecture/OVERVIEW.md → backend/Kitsune.Application/Common/Pagination/PagedResult.cs
- `Authentication & Authorization` --references--> `PasswordHashService`  [INFERRED]
  docs/api/CONVENTIONS.md → backend/Kitsune.Infrastructure/Security/PasswordHashService.cs
- `Naming Convention (Verb + Object + Context)` --references--> `searchUsersByFilter()`  [INFERRED]
  docs/api/CONVENTIONS.md → frontend/Kitsune.Web.Admin/src/entities/admin/api/adminApi.ts
- `[2026-12-19] Full Backend API Migration (Supabase -> ASP.NET Core 10 + Direct PostgreSQL/Neon)` --references--> `EnumDatabaseMapper`  [INFERRED]
  .agents/CHANGELOG.md → backend/Kitsune.Domain/Enums/EnumDatabaseMapper.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **AI Service Python Runtime Stack** — ai_service_readme_kitsune_ai_service, ai_service_requirements_fastapi, ai_service_requirements_uvicorn, ai_service_requirements_pydantic_settings, ai_service_requirements_psycopg [EXTRACTED 1.00]

## Communities (112 total, 25 thin omitted)

### Community 0 - "MobileScreens.tsx"
Cohesion: 0.24
Nodes (14): getMobileOverviewMetrics(), MobileKanjiItem, MobileOverviewMetrics, MobilePagedResult, MobilePostItem, MobileTopicItem, MobileVocabularyItem, searchMobileKanjiByFilter() (+6 more)

### Community 1 - "kitsune-post-data.sql"
Cohesion: 0.05
Nodes (25): idx_comments_kanji, idx_comments_vocabulary, idx_exam_attempt_answers_attempt, idx_exam_attempts_exam, idx_exam_attempts_user, idx_exam_questions_exam, idx_exams_creator, idx_exams_public (+17 more)

### Community 2 - "PagedResult"
Cohesion: 0.21
Nodes (9): PagedRequest, NormalizedPage, NormalizedPageSize, Offset, PagedResult, TotalPages, KanjiSummaryDto, SearchKanjiByFilterQuery (+1 more)

### Community 3 - "CancellationToken"
Cohesion: 0.11
Nodes (10): BookmarkToggleResultDto, CreateKanjiCommand, KanjiDetailDto, KanjiStructureLinkDto, LanguageDto, SrsCardMembershipDto, UpdateKanjiCommand, IDictionaryReadRepository (+2 more)

### Community 4 - "AssessmentApplicationService"
Cohesion: 0.24
Nodes (3): AssessmentEndpoints, UpdateVisibilityCommand, AssessmentApplicationService

### Community 5 - "IdentityModels.cs"
Cohesion: 0.17
Nodes (12): CreateUserByAdminCommand, ReplaceUserRolesCommand, SearchUsersByFilterQuery, UserCredentialsRecord, UserSummaryDto, GetAllRolesHandler, IIdentityReadRepository, SearchUsersByFilterHandler (+4 more)

### Community 6 - "Kitsune.Web.Admin/package.json"
Cohesion: 0.07
Nodes (28): dependencies, lottie-react, react, react-dom, react-router-dom, @tanstack/react-query, devDependencies, @types/react (+20 more)

### Community 7 - "Kitsune.App/package.json"
Cohesion: 0.09
Nodes (21): devDependencies, @babel/core, @types/react, typescript, react, @types/react, typescript, main (+13 more)

### Community 8 - "LearningReadRepository"
Cohesion: 0.15
Nodes (8): KnowledgeGraphNodeDto, KnowledgeGraphProfileDto, KnowledgeSkillCategory, Grammar, Kanji, Reading, Vocabulary, LearningReadRepository

### Community 9 - "Kitsune Visual Design System & Theme Tokens"
Cohesion: 0.40
Nodes (4): Color Palette, Component Standards, Kitsune Visual Design System & Theme Tokens, Typography

### Community 10 - "CommunityApplicationService"
Cohesion: 0.06
Nodes (26): CommunityEndpoints, CommunityApplicationService, CommunityPostDetailDto, CommunityPostSummaryDto, CreateCommunityPostCommand, CreateItemCommentCommand, CreateNotificationCommand, CreatePostCommentCommand (+18 more)

### Community 11 - "SrsRating"
Cohesion: 0.40
Nodes (5): SrsRating, Again, Easy, Good, Hard

### Community 12 - "health.py"
Cohesion: 0.13
Nodes (7): AiServiceEnvironment, AiServiceSettings, load_service_settings(), create_ai_application(), AiHealthResponse, get_ai_service_health(), ServiceHealthStatus

### Community 13 - "AdminContentPages.tsx"
Cohesion: 0.24
Nodes (19): searchAdminExamsByFilter(), searchAdminPostsByFilter(), searchAdminTopicsByFilter(), searchUsersByFilter(), AdminFilterBar(), AdminFilterBarProps, AdminPaginationBar(), AdminPaginationBarProps (+11 more)

### Community 14 - "Kitsune.Infrastructure/DependencyInjection.cs"
Cohesion: 0.14
Nodes (10): Kitsune.Infrastructure.Modules.Learning, Kitsune.Infrastructure.Modules.Community, Kitsune.Infrastructure.Persistence, Kitsune.Infrastructure.Modules.Assessment, Kitsune.Infrastructure.Modules.Dictionary, Kitsune.Application, Kitsune.Application.Modules.Community, Kitsune.Application.Modules.Dictionary (+2 more)

### Community 15 - "AdminRoutePath"
Cohesion: 0.29
Nodes (7): AdminRoutePath, Assessments, Community, Dashboard, Dictionary, Learning, Users

### Community 16 - "Kitsune.Infrastructure"
Cohesion: 0.13
Nodes (21): Kitsune.Api, Kitsune.Application, Microsoft.Extensions.DependencyInjection.Abstractions, Microsoft.NET.Sdk, Kitsune.Domain, Microsoft.NET.Sdk, Kitsune.Infrastructure, Microsoft.Extensions.DependencyInjection.Abstractions (+13 more)

### Community 17 - "expo"
Cohesion: 0.10
Nodes (19): backgroundColor, foregroundImage, adaptiveIcon, package, expo, android, icon, ios (+11 more)

### Community 18 - "scripts"
Cohesion: 0.10
Nodes (18): dependencies, @neon/config, @neon/env, description, name, private, scripts, build (+10 more)

### Community 19 - "Kitsune.Web.Admin/src/shared/i18n/I18nContext.tsx"
Cohesion: 0.15
Nodes (16): DictionaryCategory, Grammar, Kanji, Vocabulary, SupportedLocale, English, Japanese, Vietnamese (+8 more)

### Community 20 - "compilerOptions"
Cohesion: 0.11
Nodes (18): compilerOptions, allowImportingTsExtensions, baseUrl, isolatedModules, jsx, lib, module, moduleDetection (+10 more)

### Community 21 - "adminApi.ts"
Cohesion: 0.13
Nodes (21): AdminUserSummary, CommunityPostSummary, DatabaseHealthSnapshot, ExamSummary, GrammarPointSummary, KanjiSummary, LearningTopicSummary, PagedResult (+13 more)

### Community 22 - "AdminShell.tsx"
Cohesion: 0.28
Nodes (14): getAdminSystemHealth(), AdminLanguageSwitcher(), LOCALE_LABELS, AssessmentPaperIcon(), CommunityForumIcon(), DashboardGridIcon(), DatabasePulseIcon(), DictionaryBookIcon() (+6 more)

### Community 23 - ".OpenConnectionAsync"
Cohesion: 0.17
Nodes (4): CreateRadicalCommand, RadicalDto, UpdateRadicalCommand, DictionaryWriteRepository

### Community 24 - ".AddInfrastructureLayer"
Cohesion: 0.05
Nodes (37): SystemEndpoints, DatabaseHealthSnapshot, IDatabaseConnectionFactory, IsConfigured, TargetEnvironment, ISystemHealthService, SystemOverviewMetrics, ApplicationDependencyInjection (+29 more)

### Community 25 - "compilerOptions"
Cohesion: 0.14
Nodes (13): compilerOptions, allowSyntheticDefaultImports, baseUrl, jsx, module, moduleResolution, noEmit, paths (+5 more)

### Community 26 - "HttpContextCurrentUserAccessor"
Cohesion: 0.06
Nodes (15): HttpContextCurrentUserAccessor, Email, IsAdmin, IsAuthenticated, Principal, Roles, UserId, JwtAuthenticationSetup (+7 more)

### Community 27 - "Kitsune.Domain.Enums"
Cohesion: 0.28
Nodes (8): Kitsune.Application.Modules.Identity, Kitsune.Infrastructure.Modules.Identity, Kitsune.Api.Endpoints.Modules, Kitsune.Api.Configuration, Kitsune.Domain.Enums, Kitsune.Application.Common.Interfaces, Kitsune.Application.Modules.System, Kitsune.Application.Common.Pagination

### Community 28 - "Program.cs"
Cohesion: 0.12
Nodes (4): GlobalExceptionHandler, Kitsune.Api.Middleware, Kitsune.Api.Endpoints, Kitsune.Infrastructure

### Community 29 - "ExamDefinition"
Cohesion: 0.10
Nodes (17): ExamDefinition, CreatedAt, CreatorId, Description, IsPublic, JlptLevel, TimeLimitInSeconds, Title (+9 more)

### Community 30 - "Kitsune.Domain.Common"
Cohesion: 0.18
Nodes (8): CommunityPost, Content, CreatedAt, LikesCount, Title, UserId, Kitsune.Domain.Modules.Community, Kitsune.Domain.Common

### Community 31 - "Entity"
Cohesion: 0.12
Nodes (14): Entity, Id, RoleDefinition, Description, RoleName, UserAccount, AvatarUrl, CreatedAt (+6 more)

### Community 32 - "LearningTopic"
Cohesion: 0.17
Nodes (8): LearningTopic, CreatedAt, Description, ImageUrl, IsPublished, JlptLevel, Title, Kitsune.Domain.Modules.Learning

### Community 34 - "Result"
Cohesion: 0.15
Nodes (7): IAssessmentWriteRepository, Error, Result, Error, IsFailure, IsSuccess, Value

### Community 35 - "ICurrentUserAccessor"
Cohesion: 0.21
Nodes (9): LearningEndpoints, ICurrentUserAccessor, Email, IsAdmin, IsAuthenticated, Roles, UserId, PublishFlagCommand (+1 more)

### Community 36 - "KanjiEntry"
Cohesion: 0.22
Nodes (9): KanjiEntry, AmHanViet, Character, JlptLevel, Kunyomi, Meaning, Onyomi, RadicalId (+1 more)

### Community 37 - "Kitsune Admin Horizontal Logo Lockup (Logo.png)"
Cohesion: 0.50
Nodes (9): Kitsune Japanese Learning Brand Identity for Vietnamese Learners, Kitsune Admin Horizontal Logo Lockup (Logo.png), Kitsune Orange Fox Mascot Illustration, Indigo Blue Neckerchief Accent, KITSUNE Dark Brown Sans-Serif Wordmark, Horizontal Orange Accent Underline Bar, Bold Uppercase Sans-Serif Logo Typography, HỌC TIẾNG NHẬT Vietnamese Tagline (+1 more)

### Community 38 - "Public Tables & Columns"
Cohesion: 0.05
Nodes (42): Public Tables & Columns, Table `Comments`, Table `ExamAttemptAnswers`, Table `ExamAttempts`, Table `ExamQuestions`, Table `Exams`, Table `GrammarExamples`, Table `GrammarPoints` (+34 more)

### Community 39 - "VocabularyEntry"
Cohesion: 0.12
Nodes (14): GrammarPointEntry, Explanation, JlptLevel, Meaning, Structure, Title, VocabularyEntry, CreatedAt (+6 more)

### Community 40 - "CancellationToken"
Cohesion: 0.14
Nodes (8): CreateLearningLessonCommand, LearningLessonSummaryDto, SrsDueSummaryDto, SrsReviewResultDto, SrsSessionDto, UpdateLearningLessonCommand, ILearningWriteRepository, ISrsRepository

### Community 41 - "MigratedDomainAndSecurityTests.cs"
Cohesion: 0.19
Nodes (3): AuthorizationPolicies, Kitsune.Tests, Kitsune.Infrastructure.Security

### Community 42 - "Kitsune Infrastructure"
Cohesion: 0.50
Nodes (3): Database Targets, Kitsune Infrastructure, Schema Artifacts

### Community 43 - "Kitsune LogoMark Brand Asset"
Cohesion: 0.48
Nodes (7): Kitsune LogoMark Brand Asset, Clean 2D Cel-Shaded Mascot Illustration Style, Kitsune Fox Mascot Bust, Welcoming Approachable Mascot Persona, Navy Blue Tied Neckerchief, Kitsune App Visual Brand Identity, Warm Fox Orange and Cream Palette

### Community 44 - "Kitsune Admin LogoMark"
Cohesion: 0.48
Nodes (7): Kitsune Web Admin Visual Identity, Kitsune Admin LogoMark, Cel-Shaded Vector Mascot Style, Kitsune Fox Mascot Bust Portrait, Deep Navy Blue Neckerchief Accent, Transparent Curved Bust Silhouette, Warm Kitsune Orange & Cream Palette

### Community 45 - "JlptLevel"
Cohesion: 0.29
Nodes (7): JlptLevel, All, N1, N2, N3, N4, N5

### Community 48 - "Kitsune AI Service"
Cohesion: 0.40
Nodes (4): Kitsune AI Service, Local Run, psycopg[binary] (>=3.2.0), pydantic-settings (>=2.6.0)

### Community 50 - "UI, UX, Theme & Localization Rules"
Cohesion: 0.06
Nodes (29): Kitsune Engineering & Agent Rules, Mandatory Pre-Completion Checklist, Rule Index, 1. Mandatory Changelog Updates, 2. System Feature Registry (Strictly Local — NEVER Push to GitHub), 3. Targeted Verification Only, 4. Zero Leftover Temporary or Junk Files, Workflow, Change Tracking & Hygiene Rules (+21 more)

### Community 51 - "AuthApplicationService"
Cohesion: 0.14
Nodes (10): AuthEndpoints, IPasswordHashService, AuthTokenResponse, LoginByIdentifierCommand, PasswordResetDispatchResult, RegisterUserAccountCommand, RequestPasswordResetOtpCommand, ResetPasswordWithOtpCommand (+2 more)

### Community 53 - "DictionaryReadRepository"
Cohesion: 0.22
Nodes (3): KanjiComponentChipDto, VocabularySummaryDto, DictionaryReadRepository

### Community 54 - "VocabularyFolderRepository"
Cohesion: 0.19
Nodes (5): CopyItemToFolderCommand, CreateVocabularyFolderCommand, UpdateVocabularyFolderCommand, VocabularyFolderDto, VocabularyFolderRepository

### Community 58 - "LearningModels.cs"
Cohesion: 0.13
Nodes (13): DailyLearningActivityDto, IngestLearningEvidenceBatchCommand, IngestLearningEvidenceResultDto, LearningEvidenceInput, LearningLessonDetailDto, SrsBoxBucketDto, SrsDailyTrendDto, SrsStatsOverviewDto (+5 more)

### Community 64 - "DictionaryModels.cs"
Cohesion: 0.17
Nodes (9): CreateGrammarPointCommand, CreateVocabularyCommand, GrammarExampleDto, GrammarExampleInput, GrammarPointSummaryDto, SearchGrammarPointsByFilterQuery, UpdateGrammarPointCommand, UpdateVocabularyCommand (+1 more)

### Community 65 - "CancellationToken"
Cohesion: 0.24
Nodes (3): RoleSummaryDto, UserActivityLogEntryDto, IIdentityWriteRepository

### Community 66 - "LearningWriteRepository"
Cohesion: 0.22
Nodes (3): MinigameSessionDto, RecordMinigameSessionCommand, LearningWriteRepository

### Community 69 - "UserProfileDto"
Cohesion: 0.23
Nodes (3): UpdateUserByAdminCommand, UserProfileDto, IdentityWriteRepository

### Community 71 - "AssessmentModels.cs"
Cohesion: 0.20
Nodes (14): CreateExamCommand, CreateExamQuestionInput, CreateQuizCommand, CreateQuizQuestionInput, ExamAnswerSubmissionItem, ExamAttemptAnswerDto, ExamAttemptDetailDto, ExamDetailDto (+6 more)

### Community 72 - "IAssessmentReadRepository"
Cohesion: 0.17
Nodes (8): ExamAttemptSummaryDto, QuizAttemptDto, QuizModeDto, QuizSummaryDto, SearchQuizzesByFilterQuery, IAssessmentReadRepository, SearchExamsByFilterHandler, SearchQuizzesByFilterHandler

### Community 73 - "MinigameType"
Cohesion: 0.12
Nodes (8): EnumDatabaseMapper, MinigameType, BubblePop, KanaPath, Listening, MemoryMatch, JapaneseTextParser, MigratedDomainAndSecurityTests

### Community 75 - "IdentityAdminService"
Cohesion: 0.35
Nodes (3): IdentityEndpoints, UpdateUserFlagCommand, IdentityAdminService

### Community 76 - "ILearningReadRepository"
Cohesion: 0.21
Nodes (7): AddLessonItemCommand, KnowledgeSkillDto, LeaderboardEntryDto, LessonItemDetailDto, MinigameVocabularyItemDto, ILearningReadRepository, SearchLearningTopicsByFilterHandler

### Community 77 - "ExamQuestionType"
Cohesion: 0.12
Nodes (16): ExamQuestionType, ContextMeaning, General, GrammarFill, KanjiReading, KanjiWriting, Listening, ReadingCompare (+8 more)

### Community 78 - "BottomTabBar.tsx"
Cohesion: 0.21
Nodes (13): MobileTabRoute, Community, Dictionary, Home, Learning, CommunityBubbleSvg(), DictionaryBookSvg(), HomeToriiSvg() (+5 more)

### Community 79 - "KitsuneEnums.cs"
Cohesion: 0.13
Nodes (14): FolderItemCopyKind, Kanji, Vocabulary, QuizDynamicMode, KanjiToHanViet, Meaning, Mixed, Reading (+6 more)

### Community 80 - "Kitsune.App/src/app/App.tsx"
Cohesion: 0.36
Nodes (13): App(), KitsuneMobileShell(), styles, MobileLanguageBar(), CommunityScreen(), DictionaryScreen(), HomeScreen(), LearningScreen() (+5 more)

### Community 81 - "Kitsune.App/src/shared/i18n/I18nContext.tsx"
Cohesion: 0.20
Nodes (12): DictionaryCategory, Kanji, Vocabulary, MOBILE_API_ENDPOINTS, SupportedLocale, English, Japanese, Vietnamese (+4 more)

### Community 83 - "Complete REST Endpoint Catalog"
Cohesion: 0.14
Nodes (13): Assessment (`/api/assessment`), Auth & Profile (`/api/auth`), Authentication & Authorization, Community (`/api/community`), Complete REST Endpoint Catalog, Dictionary (`/api/dictionary`), Error Responses, Identity Administration (`/api/identity`, Admin) (+5 more)

### Community 84 - "MobileLanguageBar.tsx"
Cohesion: 0.20
Nodes (9): LOCALES, styles, KITSUNE_THEME, styles, EmptyTraySvg(), LoadingFoxProps, styles, lottie-react-native (+1 more)

### Community 85 - "[2026-12-19] Full Backend API Migration (Supabase -> ASP.NET Core 10 + Direct PostgreSQL/Neon)"
Cohesion: 0.24
Nodes (6): [2026-12-19] Backend Clean Architecture Flat Layout Refactor (`Kitsune.sln`), [2026-12-19] Full Backend API Migration (Supabase -> ASP.NET Core 10 + Direct PostgreSQL/Neon), [2026-12-19] Project Redesign & Monorepo Skeleton Initialization, Kitsune Changelog, ApiResultMapper, KnowledgeSkillClassifier

### Community 86 - "LearningTopicSummaryDto"
Cohesion: 0.33
Nodes (4): CreateLearningTopicCommand, LearningTopicSummaryDto, SearchLearningTopicsByFilterQuery, UpdateLearningTopicCommand

### Community 87 - "Kitsune.Web.Admin/src/app/App.tsx"
Cohesion: 0.29
Nodes (7): App(), queryClient, getAdminOverviewMetrics(), DashboardPage(), AdminI18nProvider(), resolveInitialLocale(), @tanstack/react-query

### Community 88 - ".ToDatabaseValue"
Cohesion: 0.33
Nodes (3): OtpPurpose, EmailVerification, PasswordReset

### Community 89 - ".GradeExamSubmission"
Cohesion: 0.38
Nodes (5): ExamAnswerGrader, ExamQuestionAnswerKey, ExamSubmittedAnswer, GradedExamAnswer, GradedExamSummary

### Community 90 - "SearchExamsByFilterQuery"
Cohesion: 0.33
Nodes (6): ExamSummaryDto, SearchExamsByFilterQuery, AssessmentVisibilityFilter, All, PrivateOnly, PublicOnly

### Community 91 - "KnowledgeNodeStatus"
Cohesion: 0.25
Nodes (5): KnowledgeNodeStatus, Growing, Learning, Strong, Weak

### Community 94 - "dependencies"
Cohesion: 0.25
Nodes (8): dependencies, expo, expo-status-bar, lottie-react-native, react, react-native, react-native-safe-area-context, react-native-svg

### Community 95 - "JlptLevel"
Cohesion: 0.29
Nodes (7): JlptLevel, All, N1, N2, N3, N4, N5

### Community 96 - "JlptLevel"
Cohesion: 0.29
Nodes (7): JlptLevel, All, N1, N2, N3, N4, N5

### Community 97 - "GlobalSearchEntityKind"
Cohesion: 0.40
Nodes (5): GlobalSearchEntityKind, Kanji, Post, Quiz, Vocabulary

### Community 98 - "LanguageCode"
Cohesion: 0.40
Nodes (5): LanguageCode, English, Japanese, Vietnamese, Table `Languages`

### Community 100 - "DictionaryCategory"
Cohesion: 0.50
Nodes (4): DictionaryCategory, Grammar, Kanji, Vocabulary

### Community 101 - "LearningEvidenceSourceType"
Cohesion: 0.50
Nodes (4): LearningEvidenceSourceType, Exam, Legacy, Srs

### Community 102 - "QuizModeType"
Cohesion: 0.50
Nodes (4): QuizModeType, Listening, MultipleChoice, Writing

### Community 103 - "TopicPublishFilter"
Cohesion: 0.50
Nodes (4): TopicPublishFilter, All, Draft, Published

### Community 104 - "Kitsune System Architecture"
Cohesion: 0.50
Nodes (3): 1. High-Level Topology, 2. Database Environments, Kitsune System Architecture

### Community 105 - "Kitsune Live PostgreSQL Database Schema"
Cohesion: 0.50
Nodes (3): Kitsune Live PostgreSQL Database Schema, Schema Artifacts, Views & Functions

### Community 106 - "AccountStatusFilter"
Cohesion: 0.50
Nodes (4): AccountStatusFilter, Active, All, Inactive

### Community 107 - "Kitsune — Japanese Learning Platform"
Cohesion: 0.50
Nodes (3): Kitsune — Japanese Learning Platform, Quick Start, Repository Structure

## Knowledge Gaps
- **450 isolated node(s):** `kitsune-ai-service`, `AuthorizationPolicies`, `Principal`, `IsAuthenticated`, `UserId` (+445 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 570 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **25 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Naming Convention (Verb + Object + Context)` connect `Complete REST Endpoint Catalog` to `AdminContentPages.tsx`?**
  _High betweenness centrality (0.205) - this node is a cross-community bridge._
- **Why does `searchUsersByFilter()` connect `AdminContentPages.tsx` to `Complete REST Endpoint Catalog`, `adminApi.ts`?**
  _High betweenness centrality (0.204) - this node is a cross-community bridge._
- **What connects `kitsune-ai-service`, `AuthorizationPolicies`, `Principal` to the rest of the system?**
  _450 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `kitsune-post-data.sql` be split into smaller, more focused modules?**
  _Cohesion score 0.05004389815627744 - nodes in this community are weakly interconnected._
- **Should `CancellationToken` be split into smaller, more focused modules?**
  _Cohesion score 0.10774410774410774 - nodes in this community are weakly interconnected._
- **Should `Kitsune.Web.Admin/package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.06666666666666667 - nodes in this community are weakly interconnected._
- **Should `Kitsune.App/package.json` be split into smaller, more focused modules?**
  _Cohesion score 0.09090909090909091 - nodes in this community are weakly interconnected._