# Kitsune Live PostgreSQL Database Schema

Exported from Supabase project `wzwwopifwhijewbmyywz` (PostgreSQL 17.6, 42 tables + 1 view = 43 public relations, ~705,000 rows).

## Schema Artifacts
- `infrastructure/database/supabase-schema-raw.sql` - Verbatim Supabase public schema dump including RLS policies.
- `infrastructure/database/kitsune-portable-schema.sql` - Portable PostgreSQL schema without Supabase-only auth RLS.
- `infrastructure/database/kitsune-pre-data.sql` - Tables, sequences, functions, views, and defaults (applied before bulk data load).
- `infrastructure/database/kitsune-post-data.sql` - Primary keys, unique constraints, indexes, triggers, and foreign keys (applied after bulk data load).

## Public Tables & Columns

### Table `Comments`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `PostId` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `Content` | `text NOT NULL` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |
| `VocabularyId` | `bigint` |
| `KanjiId` | `bigint` |

### Table `ExamAttemptAnswers`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `AttemptId` | `bigint NOT NULL` |
| `QuestionId` | `bigint NOT NULL` |
| `SelectedAnswer` | `text` |
| `IsCorrect` | `boolean DEFAULT false NOT NULL` |

### Table `ExamAttempts`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `ExamId` | `bigint NOT NULL` |
| `UserId` | `bigint NOT NULL` |
| `AccuracyPercentage` | `double precision DEFAULT 0 NOT NULL` |
| `TimeSpentInSeconds` | `integer DEFAULT 0 NOT NULL` |
| `CorrectAnswersCount` | `integer DEFAULT 0 NOT NULL` |
| `TotalQuestionsCount` | `integer DEFAULT 0 NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `ExamQuestions`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `ExamId` | `bigint NOT NULL` |
| `QuestionType` | `text NOT NULL` |
| `QuestionText` | `text` |
| `PassageText` | `text` |
| `OptionsJson` | `jsonb DEFAULT '[]'::jsonb NOT NULL` |
| `CorrectAnswer` | `text NOT NULL` |
| `Explanation` | `text` |
| `OrderIndex` | `integer DEFAULT 0 NOT NULL` |

### Table `Exams`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `CreatorId` | `bigint NOT NULL` |
| `Title` | `text NOT NULL` |
| `Description` | `text` |
| `JlptLevel` | `integer` |
| `TimeLimitInSeconds` | `integer` |
| `IsPublic` | `boolean DEFAULT false NOT NULL` |
| `IsDeleted` | `boolean DEFAULT false NOT NULL` |
| `DeletedAt` | `timestamp with time zone` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `GrammarExamples`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `GrammarId` | `bigint NOT NULL` |
| `JapaneseText` | `text NOT NULL` |
| `Reading` | `text` |
| `MeaningVi` | `text` |
| `OrderIndex` | `integer DEFAULT 0 NOT NULL` |

### Table `GrammarPoints`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `Title` | `text NOT NULL` |
| `Meaning` | `text NOT NULL` |
| `Structure` | `text` |
| `JlptLevel` | `integer` |
| `Explanation` | `text` |
| `IsDeleted` | `boolean DEFAULT false NOT NULL` |
| `DeletedAt` | `timestamp with time zone` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `Kanji`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `RadicalId` | `integer` |
| `Character` | `character varying(10) NOT NULL` |
| `Onyomi` | `text` |
| `Kunyomi` | `text` |
| `AmHanViet` | `text NOT NULL` |
| `Meaning` | `text NOT NULL` |
| `StrokeCount` | `integer NOT NULL` |
| `JlptLevel` | `integer` |
| `Mnemonic` | `text` |

### Table `KanjiBookmarks`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `KanjiId` | `integer NOT NULL` |
| `PinnedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `KanjiComponents`

| Column | Definition |
|--------|------------|
| `VocabularyId` | `integer NOT NULL` |
| `KanjiId` | `integer NOT NULL` |
| `Order` | `integer DEFAULT 1 NOT NULL` |

### Table `KanjiStructures`

| Column | Definition |
|--------|------------|
| `ParentKanjiId` | `integer NOT NULL` |
| `ChildKanjiId` | `integer NOT NULL` |
| `Sequence` | `integer DEFAULT 1 NOT NULL` |

### Table `KnowledgeSkills`

| Column | Definition |
|--------|------------|
| `Code` | `text NOT NULL` |
| `Label` | `text NOT NULL` |
| `Category` | `text NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `Languages`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `LanguageCode` | `character varying(10) NOT NULL` |
| `LanguageName` | `text NOT NULL` |
| `IconUrl` | `character varying(250)` |
| `IsActive` | `boolean DEFAULT true NOT NULL` |

### Table `LearningEvidence`

| Column | Definition |
|--------|------------|
| `Id` | `uuid DEFAULT gen_random_uuid() NOT NULL` |
| `UserId` | `bigint NOT NULL` |
| `SkillCode` | `text NOT NULL` |
| `SourceType` | `text NOT NULL` |
| `SourceCardId` | `bigint` |
| `SourceAttemptId` | `bigint` |
| `SourceQuestionId` | `bigint` |
| `SessionKey` | `uuid NOT NULL` |
| `QuestionMode` | `text NOT NULL` |
| `ItemType` | `text` |
| `VocabularyId` | `bigint` |
| `KanjiId` | `bigint` |
| `StrokeCount` | `integer` |
| `IsCorrect` | `boolean NOT NULL` |
| `ResponseTimeMs` | `integer` |
| `Properties` | `jsonb DEFAULT '{}'::jsonb NOT NULL` |
| `OccurredAt` | `timestamp with time zone DEFAULT now() NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `LearningStat`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `Date` | `date DEFAULT CURRENT_DATE NOT NULL` |
| `KanjiLearned` | `integer DEFAULT 0 NOT NULL` |
| `VocabLearned` | `integer DEFAULT 0 NOT NULL` |
| `CardsReviewed` | `integer DEFAULT 0 NOT NULL` |
| `QuizQuestionsAnswered` | `integer DEFAULT 0 NOT NULL` |
| `MinutesSpent` | `integer DEFAULT 0 NOT NULL` |
| `DailyStreak` | `integer DEFAULT 0 NOT NULL` |

### Table `LessonItems`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `LessonId` | `bigint NOT NULL` |
| `VocabularyId` | `bigint` |
| `KanjiId` | `bigint` |
| `SourceFolderId` | `bigint` |
| `OrderIndex` | `integer DEFAULT 0 NOT NULL` |
| `ExampleSentence` | `text` |
| `ExampleTranslation` | `text` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `Lessons`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `TopicId` | `bigint NOT NULL` |
| `Title` | `text NOT NULL` |
| `Description` | `text` |
| `OrderIndex` | `integer DEFAULT 0 NOT NULL` |
| `EstimatedMinutes` | `integer DEFAULT 10 NOT NULL` |
| `IsPublished` | `boolean DEFAULT false NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `MinigameSessions`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `UserId` | `bigint NOT NULL` |
| `GameType` | `text NOT NULL` |
| `Score` | `integer DEFAULT 0 NOT NULL` |
| `CorrectCount` | `integer DEFAULT 0 NOT NULL` |
| `WrongCount` | `integer DEFAULT 0 NOT NULL` |
| `DurationSeconds` | `integer DEFAULT 0 NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `Notification`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `Title` | `character varying(150) NOT NULL` |
| `Message` | `character varying(500) NOT NULL` |
| `IsRead` | `boolean DEFAULT false NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |
| `Type` | `text DEFAULT 'system'::text NOT NULL` |
| `RelatedPostId` | `text` |
| `RelatedCommentId` | `integer` |
| `RelatedUserId` | `integer` |

### Table `OtpCodes`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `Code` | `character varying(10) NOT NULL` |
| `Purpose` | `character varying(50) NOT NULL` |
| `ExpiredAt` | `timestamp without time zone NOT NULL` |
| `IsUsed` | `boolean DEFAULT false NOT NULL` |

### Table `PostComments`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `PostId` | `bigint NOT NULL` |
| `UserId` | `bigint NOT NULL` |
| `Content` | `text NOT NULL` |
| `ParentCommentId` | `bigint` |
| `LikesCount` | `integer DEFAULT 0 NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |
| `ImageUrl` | `text` |

### Table `Posts`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `Title` | `text NOT NULL` |
| `Content` | `text NOT NULL` |
| `LikesCount` | `integer DEFAULT 0 NOT NULL` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |
| `QuizId` | `integer` |
| `ImageUrl` | `text` |

### Table `QuizAttempts`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `QuizId` | `integer NOT NULL` |
| `CorrectAnswersCount` | `integer NOT NULL` |
| `TotalQuestionsCount` | `integer NOT NULL` |
| `AccuracyPercentage` | `numeric(5,2) NOT NULL` |
| `TimeSpentInSeconds` | `integer NOT NULL` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `QuizModes`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `ModeCode` | `character varying(50) NOT NULL` |
| `ModeName` | `text NOT NULL` |
| `Description` | `text` |
| `IsActive` | `boolean DEFAULT true NOT NULL` |

### Table `QuizQuestions`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `QuizId` | `integer NOT NULL` |
| `VocabularyId` | `integer` |
| `QuestionText` | `text NOT NULL` |
| `OptionsJson` | `jsonb NOT NULL` |
| `CorrectAnswer` | `text NOT NULL` |

### Table `QuizSources`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `QuizId` | `integer NOT NULL` |
| `FolderId` | `integer` |
| `VocabularyId` | `integer` |
| `MaxQuestions` | `integer DEFAULT 20 NOT NULL` |

### Table `Quizzes`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `CreatorId` | `integer NOT NULL` |
| `QuizModeId` | `integer NOT NULL` |
| `Title` | `text NOT NULL` |
| `Description` | `text` |
| `TimeLimitInSeconds` | `integer DEFAULT 0 NOT NULL` |
| `IsPublic` | `boolean DEFAULT true NOT NULL` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `Radical`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `RadicalCharacter` | `character varying(10) NOT NULL` |
| `RadicalName` | `text NOT NULL` |
| `EnglishName` | `character varying(100)` |
| `Description` | `text` |

### Table `Role`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `RoleName` | `character varying(50) NOT NULL` |
| `Description` | `text` |

### Table `SRSCards`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `VocabularyId` | `integer` |
| `KanjiId` | `integer` |
| `BoxLevel` | `integer DEFAULT 1 NOT NULL` |
| `EaseFactor` | `numeric(4,2) DEFAULT 2.50 NOT NULL` |
| `IntervalDays` | `integer DEFAULT 0 NOT NULL` |
| `Repetitions` | `integer DEFAULT 0 NOT NULL` |
| `NextReviewDate` | `timestamp without time zone NOT NULL` |
| `LastReviewedAt` | `timestamp without time zone` |

### Table `SRSReviewLogs`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `CardId` | `integer NOT NULL` |
| `Rating` | `integer NOT NULL` |
| `OldBoxLevel` | `integer NOT NULL` |
| `NewBoxLevel` | `integer NOT NULL` |
| `OldEaseFactor` | `numeric(4,2) NOT NULL` |
| `NewEaseFactor` | `numeric(4,2) NOT NULL` |
| `ReviewedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `SrsCardLessons`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `UserId` | `bigint NOT NULL` |
| `CardId` | `bigint NOT NULL` |
| `LessonItemId` | `bigint NOT NULL` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `SystemExceptionLogs`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer` |
| `ExceptionType` | `character varying(250) NOT NULL` |
| `ControllerAction` | `character varying(250)` |
| `Message` | `text NOT NULL` |
| `StackTrace` | `text NOT NULL` |
| `Timestamp` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `Topics`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `Title` | `text NOT NULL` |
| `Description` | `text` |
| `ImageUrl` | `text` |
| `JlptLevel` | `integer` |
| `IsPublished` | `boolean DEFAULT false NOT NULL` |
| `CreatedBy` | `bigint` |
| `CreatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |
| `UpdatedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |

### Table `UserActivityLogs`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `Action` | `character varying(100) NOT NULL` |
| `Description` | `text` |
| `IpAddress` | `character varying(50)` |
| `UserAgent` | `character varying(500)` |
| `Timestamp` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `UserLessonProgress`

| Column | Definition |
|--------|------------|
| `Id` | `bigint NOT NULL` |
| `UserId` | `bigint NOT NULL` |
| `LessonId` | `bigint NOT NULL` |
| `CompletedItemCount` | `integer DEFAULT 0 NOT NULL` |
| `LastItemId` | `bigint` |
| `StartedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |
| `LastStudiedAt` | `timestamp with time zone DEFAULT now() NOT NULL` |
| `CompletedAt` | `timestamp with time zone` |

### Table `UserQuizStats`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `TotalAttempts` | `integer DEFAULT 0 NOT NULL` |
| `TotalCorrectAnswers` | `integer DEFAULT 0 NOT NULL` |
| `TotalQuestionsAnswered` | `integer DEFAULT 0 NOT NULL` |
| `AverageAccuracy` | `numeric(5,2) DEFAULT 0.00 NOT NULL` |

### Table `User_Role`

| Column | Definition |
|--------|------------|
| `UserId` | `integer NOT NULL` |
| `RoleId` | `integer NOT NULL` |

### Table `Users`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `Username` | `character varying(50) NOT NULL` |
| `PasswordHash` | `text NOT NULL` |
| `Email` | `character varying(100) NOT NULL` |
| `FullName` | `text` |
| `AvatarUrl` | `character varying(500)` |
| `IsActive` | `boolean DEFAULT true NOT NULL` |
| `IsVerified` | `boolean DEFAULT false NOT NULL` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |
| `UpdatedAt` | `timestamp without time zone` |

### Table `Vocabularies`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `FolderId` | `integer NOT NULL` |
| `LanguageId` | `integer NOT NULL` |
| `Word` | `text NOT NULL` |
| `Pronunciation` | `text` |
| `Meaning` | `text NOT NULL` |
| `SpecificData` | `jsonb` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `VocabularyBookmarks`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `VocabularyId` | `integer NOT NULL` |
| `IsPinned` | `boolean DEFAULT true NOT NULL` |
| `PinnedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

### Table `VocabularyFolder`

| Column | Definition |
|--------|------------|
| `Id` | `integer NOT NULL` |
| `UserId` | `integer NOT NULL` |
| `FolderName` | `text NOT NULL` |
| `Description` | `text` |
| `IsPublic` | `boolean DEFAULT false NOT NULL` |
| `CreatedAt` | `timestamp without time zone DEFAULT now() NOT NULL` |

## Views & Functions
- View: `public."LearningKnowledgeStats"` (security_invoker = true)
- Function: `public.handle_new_auth_user()`
- Function: `public.sync_learned_folder_lesson_progress()` (Trigger on `LessonItems`)
