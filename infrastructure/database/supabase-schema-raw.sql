--
-- PostgreSQL database dump
--

\restrict Xv4Vo4MN3vVg8B9IGCGXJbcu20XVmcFpBvmmpT0JA9YAwzqfhsFo6C8rApGgnzn

-- Dumped from database version 17.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: public; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA public;


--
-- Name: SCHEMA public; Type: COMMENT; Schema: -; Owner: -
--

COMMENT ON SCHEMA public IS 'standard public schema';


--
-- Name: handle_new_auth_user(); Type: FUNCTION; Schema: public; Owner: -
--

CREATE FUNCTION public.handle_new_auth_user() RETURNS trigger
    LANGUAGE plpgsql SECURITY DEFINER
    SET search_path TO 'public'
    AS $$
DECLARE
  v_username TEXT;
  v_role_id  INT;
  v_user_id  INT;
BEGIN
  v_username := left(
    regexp_replace(split_part(NEW.email, '@', 1), '[^a-zA-Z0-9_]', '_', 'g'), 40
  ) || '_' || (EXTRACT(EPOCH FROM NOW())::BIGINT % 10000)::TEXT;

  INSERT INTO "Users" ("Username","PasswordHash","Email","FullName","IsVerified","IsActive")
  VALUES (
    left(v_username, 50), 'SUPABASE_AUTH', NEW.email,
    COALESCE(NEW.raw_user_meta_data->>'full_name', NULL),
    (NEW.email_confirmed_at IS NOT NULL), TRUE
  )
  ON CONFLICT ("Email") DO NOTHING
  RETURNING "Id" INTO v_user_id;

  IF v_user_id IS NOT NULL THEN
    SELECT "Id" INTO v_role_id FROM "Role" WHERE "RoleName" = 'USER';
    IF v_role_id IS NOT NULL THEN
      INSERT INTO "User_Role" ("UserId","RoleId")
      VALUES (v_user_id, v_role_id) ON CONFLICT DO NOTHING;
    END IF;
  END IF;
  RETURN NEW;
END;
$$;


--
-- Name: sync_learned_folder_lesson_progress(); Type: FUNCTION; Schema: public; Owner: -
--

CREATE FUNCTION public.sync_learned_folder_lesson_progress() RETURNS trigger
    LANGUAGE plpgsql SECURITY DEFINER
    SET search_path TO 'public'
    AS $$
declare
  folder_user_id bigint;
  lesson_item_count integer;
  last_lesson_item_id bigint;
begin
  if new."SourceFolderId" is null then
    return new;
  end if;

  select folder."UserId"
    into folder_user_id
  from "VocabularyFolder" as folder
  where folder."Id" = new."SourceFolderId";

  if folder_user_id is null then
    return new;
  end if;

  -- Every item in the lesson must come from folders owned by the same learner,
  -- and every vocabulary in each source folder must already have left box 0.
  if exists (
    select 1
    from "LessonItems" as lesson_item
    left join "VocabularyFolder" as source_folder
      on source_folder."Id" = lesson_item."SourceFolderId"
    where lesson_item."LessonId" = new."LessonId"
      and (
        lesson_item."SourceFolderId" is null
        or source_folder."UserId" is distinct from folder_user_id
        or not exists (
          select 1
          from "Vocabularies" as folder_vocabulary
          where folder_vocabulary."FolderId" = source_folder."Id"
        )
        or exists (
          select 1
          from "Vocabularies" as folder_vocabulary
          where folder_vocabulary."FolderId" = source_folder."Id"
            and not exists (
              select 1
              from "SRSCards" as card
              where card."UserId" = folder_user_id
                and card."VocabularyId" = folder_vocabulary."Id"
                and card."BoxLevel" > 0
            )
        )
      )
  ) then
    return new;
  end if;

  select count(*)::integer
    into lesson_item_count
  from "LessonItems"
  where "LessonId" = new."LessonId";

  select "Id"
    into last_lesson_item_id
  from "LessonItems"
  where "LessonId" = new."LessonId"
  order by "OrderIndex" desc, "Id" desc
  limit 1;

  insert into "UserLessonProgress" (
    "UserId",
    "LessonId",
    "CompletedItemCount",
    "LastItemId",
    "StartedAt",
    "LastStudiedAt",
    "CompletedAt"
  )
  values (
    folder_user_id,
    new."LessonId",
    lesson_item_count,
    last_lesson_item_id,
    now(),
    now(),
    now()
  )
  on conflict ("UserId", "LessonId") do update
  set "CompletedItemCount" = excluded."CompletedItemCount",
      "LastItemId" = excluded."LastItemId",
      "LastStudiedAt" = excluded."LastStudiedAt",
      "CompletedAt" = excluded."CompletedAt";

  return new;
end;
$$;


SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: Comments; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Comments" (
    "Id" integer NOT NULL,
    "PostId" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Content" text NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL,
    "VocabularyId" bigint,
    "KanjiId" bigint,
    CONSTRAINT "Comments_target_check" CHECK (((("VocabularyId" IS NOT NULL) AND ("KanjiId" IS NULL)) OR (("VocabularyId" IS NULL) AND ("KanjiId" IS NOT NULL))))
);


--
-- Name: Comments_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Comments_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Comments_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Comments_Id_seq" OWNED BY public."Comments"."Id";


--
-- Name: ExamAttemptAnswers; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."ExamAttemptAnswers" (
    "Id" bigint NOT NULL,
    "AttemptId" bigint NOT NULL,
    "QuestionId" bigint NOT NULL,
    "SelectedAnswer" text,
    "IsCorrect" boolean DEFAULT false NOT NULL
);


--
-- Name: ExamAttemptAnswers_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."ExamAttemptAnswers" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."ExamAttemptAnswers_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ExamAttempts; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."ExamAttempts" (
    "Id" bigint NOT NULL,
    "ExamId" bigint NOT NULL,
    "UserId" bigint NOT NULL,
    "AccuracyPercentage" double precision DEFAULT 0 NOT NULL,
    "TimeSpentInSeconds" integer DEFAULT 0 NOT NULL,
    "CorrectAnswersCount" integer DEFAULT 0 NOT NULL,
    "TotalQuestionsCount" integer DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL
);


--
-- Name: ExamAttempts_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."ExamAttempts" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."ExamAttempts_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: ExamQuestions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."ExamQuestions" (
    "Id" bigint NOT NULL,
    "ExamId" bigint NOT NULL,
    "QuestionType" text NOT NULL,
    "QuestionText" text,
    "PassageText" text,
    "OptionsJson" jsonb DEFAULT '[]'::jsonb NOT NULL,
    "CorrectAnswer" text NOT NULL,
    "Explanation" text,
    "OrderIndex" integer DEFAULT 0 NOT NULL
);


--
-- Name: ExamQuestions_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."ExamQuestions" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."ExamQuestions_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: Exams; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Exams" (
    "Id" bigint NOT NULL,
    "CreatorId" bigint NOT NULL,
    "Title" text NOT NULL,
    "Description" text,
    "JlptLevel" integer,
    "TimeLimitInSeconds" integer,
    "IsPublic" boolean DEFAULT false NOT NULL,
    "IsDeleted" boolean DEFAULT false NOT NULL,
    "DeletedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "Exams_JlptLevel_check" CHECK ((("JlptLevel" >= 1) AND ("JlptLevel" <= 5))),
    CONSTRAINT "Exams_Title_check" CHECK ((char_length(TRIM(BOTH FROM "Title")) > 0))
);


--
-- Name: Exams_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."Exams" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Exams_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: GrammarExamples; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."GrammarExamples" (
    "Id" bigint NOT NULL,
    "GrammarId" bigint NOT NULL,
    "JapaneseText" text NOT NULL,
    "Reading" text,
    "MeaningVi" text,
    "OrderIndex" integer DEFAULT 0 NOT NULL,
    CONSTRAINT "GrammarExamples_JapaneseText_check" CHECK ((char_length(TRIM(BOTH FROM "JapaneseText")) > 0))
);


--
-- Name: GrammarExamples_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."GrammarExamples" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."GrammarExamples_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: GrammarPoints; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."GrammarPoints" (
    "Id" bigint NOT NULL,
    "Title" text NOT NULL,
    "Meaning" text NOT NULL,
    "Structure" text,
    "JlptLevel" integer,
    "Explanation" text,
    "IsDeleted" boolean DEFAULT false NOT NULL,
    "DeletedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "GrammarPoints_JlptLevel_check" CHECK ((("JlptLevel" >= 1) AND ("JlptLevel" <= 5))),
    CONSTRAINT "GrammarPoints_Meaning_check" CHECK ((char_length(TRIM(BOTH FROM "Meaning")) > 0)),
    CONSTRAINT "GrammarPoints_Title_check" CHECK ((char_length(TRIM(BOTH FROM "Title")) > 0))
);


--
-- Name: GrammarPoints_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."GrammarPoints" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."GrammarPoints_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: Kanji; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Kanji" (
    "Id" integer NOT NULL,
    "RadicalId" integer,
    "Character" character varying(10) NOT NULL,
    "Onyomi" text,
    "Kunyomi" text,
    "AmHanViet" text NOT NULL,
    "Meaning" text NOT NULL,
    "StrokeCount" integer NOT NULL,
    "JlptLevel" integer,
    "Mnemonic" text
);


--
-- Name: KanjiBookmarks; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KanjiBookmarks" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "KanjiId" integer NOT NULL,
    "PinnedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: KanjiBookmarks_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."KanjiBookmarks_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: KanjiBookmarks_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."KanjiBookmarks_Id_seq" OWNED BY public."KanjiBookmarks"."Id";


--
-- Name: KanjiComponents; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KanjiComponents" (
    "VocabularyId" integer NOT NULL,
    "KanjiId" integer NOT NULL,
    "Order" integer DEFAULT 1 NOT NULL
);


--
-- Name: KanjiStructures; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KanjiStructures" (
    "ParentKanjiId" integer NOT NULL,
    "ChildKanjiId" integer NOT NULL,
    "Sequence" integer DEFAULT 1 NOT NULL
);


--
-- Name: Kanji_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Kanji_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Kanji_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Kanji_Id_seq" OWNED BY public."Kanji"."Id";


--
-- Name: KnowledgeSkills; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KnowledgeSkills" (
    "Code" text NOT NULL,
    "Label" text NOT NULL,
    "Category" text NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "KnowledgeSkills_Category_check" CHECK (("Category" = ANY (ARRAY['VOCABULARY'::text, 'KANJI'::text, 'GRAMMAR'::text, 'READING'::text]))),
    CONSTRAINT "KnowledgeSkills_Label_check" CHECK ((char_length(TRIM(BOTH FROM "Label")) > 0))
);


--
-- Name: TABLE "KnowledgeSkills"; Type: COMMENT; Schema: public; Owner: -
--

COMMENT ON TABLE public."KnowledgeSkills" IS 'Canonical capability nodes used by the learner knowledge graph.';


--
-- Name: Languages; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Languages" (
    "Id" integer NOT NULL,
    "LanguageCode" character varying(10) NOT NULL,
    "LanguageName" text NOT NULL,
    "IconUrl" character varying(250),
    "IsActive" boolean DEFAULT true NOT NULL
);


--
-- Name: Languages_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Languages_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Languages_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Languages_Id_seq" OWNED BY public."Languages"."Id";


--
-- Name: LearningEvidence; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."LearningEvidence" (
    "Id" uuid DEFAULT gen_random_uuid() NOT NULL,
    "UserId" bigint NOT NULL,
    "SkillCode" text NOT NULL,
    "SourceType" text NOT NULL,
    "SourceCardId" bigint,
    "SourceAttemptId" bigint,
    "SourceQuestionId" bigint,
    "SessionKey" uuid NOT NULL,
    "QuestionMode" text NOT NULL,
    "ItemType" text,
    "VocabularyId" bigint,
    "KanjiId" bigint,
    "StrokeCount" integer,
    "IsCorrect" boolean NOT NULL,
    "ResponseTimeMs" integer,
    "Properties" jsonb DEFAULT '{}'::jsonb NOT NULL,
    "OccurredAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "LearningEvidence_ItemType_check" CHECK (("ItemType" = ANY (ARRAY['VOCABULARY'::text, 'KANJI'::text, 'GRAMMAR'::text, 'READING'::text]))),
    CONSTRAINT "LearningEvidence_QuestionMode_check" CHECK ((char_length(TRIM(BOTH FROM "QuestionMode")) > 0)),
    CONSTRAINT "LearningEvidence_ResponseTimeMs_check" CHECK ((("ResponseTimeMs" IS NULL) OR ("ResponseTimeMs" >= 0))),
    CONSTRAINT "LearningEvidence_SourceType_check" CHECK (("SourceType" = ANY (ARRAY['SRS'::text, 'EXAM'::text, 'LEGACY'::text]))),
    CONSTRAINT "LearningEvidence_StrokeCount_check" CHECK ((("StrokeCount" IS NULL) OR ("StrokeCount" >= 0))),
    CONSTRAINT "LearningEvidence_check" CHECK (((("SourceType" = 'SRS'::text) AND ("SourceCardId" IS NOT NULL) AND ("SourceAttemptId" IS NULL)) OR (("SourceType" = 'EXAM'::text) AND ("SourceAttemptId" IS NOT NULL) AND ("SourceCardId" IS NULL)) OR (("SourceType" = 'LEGACY'::text) AND ("SourceAttemptId" IS NULL) AND ("SourceCardId" IS NULL))))
);


--
-- Name: TABLE "LearningEvidence"; Type: COMMENT; Schema: public; Owner: -
--

COMMENT ON TABLE public."LearningEvidence" IS 'Append-only evidence edges from a learner to a capability, produced by SRS or exams.';


--
-- Name: LearningKnowledgeStats; Type: VIEW; Schema: public; Owner: -
--

CREATE VIEW public."LearningKnowledgeStats" WITH (security_invoker='true') AS
 SELECT evidence."UserId",
    skill."Code" AS "SkillCode",
    skill."Label",
    skill."Category",
    (count(*))::integer AS "Attempts",
    (count(*) FILTER (WHERE evidence."IsCorrect"))::integer AS "Correct",
    (round((((count(*) FILTER (WHERE evidence."IsCorrect"))::numeric * (100)::numeric) / (NULLIF(count(*), 0))::numeric)))::integer AS "Score",
    max(evidence."OccurredAt") AS "LastEvidenceAt"
   FROM (public."LearningEvidence" evidence
     JOIN public."KnowledgeSkills" skill ON ((skill."Code" = evidence."SkillCode")))
  GROUP BY evidence."UserId", skill."Code", skill."Label", skill."Category";


--
-- Name: VIEW "LearningKnowledgeStats"; Type: COMMENT; Schema: public; Owner: -
--

COMMENT ON VIEW public."LearningKnowledgeStats" IS 'RLS-aware per-user capability aggregation for Knowledge Graph rendering.';


--
-- Name: LearningStat; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."LearningStat" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Date" date DEFAULT CURRENT_DATE NOT NULL,
    "KanjiLearned" integer DEFAULT 0 NOT NULL,
    "VocabLearned" integer DEFAULT 0 NOT NULL,
    "CardsReviewed" integer DEFAULT 0 NOT NULL,
    "QuizQuestionsAnswered" integer DEFAULT 0 NOT NULL,
    "MinutesSpent" integer DEFAULT 0 NOT NULL,
    "DailyStreak" integer DEFAULT 0 NOT NULL
);


--
-- Name: LearningStat_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."LearningStat_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: LearningStat_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."LearningStat_Id_seq" OWNED BY public."LearningStat"."Id";


--
-- Name: LessonItems; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."LessonItems" (
    "Id" bigint NOT NULL,
    "LessonId" bigint NOT NULL,
    "VocabularyId" bigint,
    "KanjiId" bigint,
    "SourceFolderId" bigint,
    "OrderIndex" integer DEFAULT 0 NOT NULL,
    "ExampleSentence" text,
    "ExampleTranslation" text,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "LessonItems_check" CHECK ((((("VocabularyId" IS NOT NULL))::integer + (("KanjiId" IS NOT NULL))::integer) = 1))
);


--
-- Name: LessonItems_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."LessonItems" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."LessonItems_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: Lessons; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Lessons" (
    "Id" bigint NOT NULL,
    "TopicId" bigint NOT NULL,
    "Title" text NOT NULL,
    "Description" text,
    "OrderIndex" integer DEFAULT 0 NOT NULL,
    "EstimatedMinutes" integer DEFAULT 10 NOT NULL,
    "IsPublished" boolean DEFAULT false NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "Lessons_EstimatedMinutes_check" CHECK ((("EstimatedMinutes" >= 1) AND ("EstimatedMinutes" <= 180))),
    CONSTRAINT "Lessons_Title_check" CHECK ((char_length(TRIM(BOTH FROM "Title")) > 0))
);


--
-- Name: Lessons_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."Lessons" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Lessons_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: MinigameSessions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."MinigameSessions" (
    "Id" bigint NOT NULL,
    "UserId" bigint NOT NULL,
    "GameType" text NOT NULL,
    "Score" integer DEFAULT 0 NOT NULL,
    "CorrectCount" integer DEFAULT 0 NOT NULL,
    "WrongCount" integer DEFAULT 0 NOT NULL,
    "DurationSeconds" integer DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "MinigameSessions_GameType_check" CHECK (("GameType" = ANY (ARRAY['BUBBLE_POP'::text, 'KANA_PATH'::text, 'MEMORY_MATCH'::text, 'LISTENING'::text])))
);


--
-- Name: MinigameSessions_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."MinigameSessions" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."MinigameSessions_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: Notification; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Notification" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Title" character varying(150) NOT NULL,
    "Message" character varying(500) NOT NULL,
    "IsRead" boolean DEFAULT false NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "Type" text DEFAULT 'system'::text NOT NULL,
    "RelatedPostId" text,
    "RelatedCommentId" integer,
    "RelatedUserId" integer
);


--
-- Name: Notification_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Notification_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Notification_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Notification_Id_seq" OWNED BY public."Notification"."Id";


--
-- Name: OtpCodes; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."OtpCodes" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Code" character varying(10) NOT NULL,
    "Purpose" character varying(50) NOT NULL,
    "ExpiredAt" timestamp without time zone NOT NULL,
    "IsUsed" boolean DEFAULT false NOT NULL
);


--
-- Name: OtpCodes_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."OtpCodes_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: OtpCodes_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."OtpCodes_Id_seq" OWNED BY public."OtpCodes"."Id";


--
-- Name: PostComments; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."PostComments" (
    "Id" bigint NOT NULL,
    "PostId" bigint NOT NULL,
    "UserId" bigint NOT NULL,
    "Content" text NOT NULL,
    "ParentCommentId" bigint,
    "LikesCount" integer DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "ImageUrl" text
);


--
-- Name: PostComments_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."PostComments_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: PostComments_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."PostComments_Id_seq" OWNED BY public."PostComments"."Id";


--
-- Name: Posts; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Posts" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Title" text NOT NULL,
    "Content" text NOT NULL,
    "LikesCount" integer DEFAULT 0 NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL,
    "QuizId" integer,
    "ImageUrl" text
);


--
-- Name: Posts_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Posts_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Posts_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Posts_Id_seq" OWNED BY public."Posts"."Id";


--
-- Name: QuizAttempts; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."QuizAttempts" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "QuizId" integer NOT NULL,
    "CorrectAnswersCount" integer NOT NULL,
    "TotalQuestionsCount" integer NOT NULL,
    "AccuracyPercentage" numeric(5,2) NOT NULL,
    "TimeSpentInSeconds" integer NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: QuizAttempts_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."QuizAttempts_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: QuizAttempts_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."QuizAttempts_Id_seq" OWNED BY public."QuizAttempts"."Id";


--
-- Name: QuizModes; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."QuizModes" (
    "Id" integer NOT NULL,
    "ModeCode" character varying(50) NOT NULL,
    "ModeName" text NOT NULL,
    "Description" text,
    "IsActive" boolean DEFAULT true NOT NULL
);


--
-- Name: QuizModes_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."QuizModes_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: QuizModes_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."QuizModes_Id_seq" OWNED BY public."QuizModes"."Id";


--
-- Name: QuizQuestions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."QuizQuestions" (
    "Id" integer NOT NULL,
    "QuizId" integer NOT NULL,
    "VocabularyId" integer,
    "QuestionText" text NOT NULL,
    "OptionsJson" jsonb NOT NULL,
    "CorrectAnswer" text NOT NULL
);


--
-- Name: QuizQuestions_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."QuizQuestions_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: QuizQuestions_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."QuizQuestions_Id_seq" OWNED BY public."QuizQuestions"."Id";


--
-- Name: QuizSources; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."QuizSources" (
    "Id" integer NOT NULL,
    "QuizId" integer NOT NULL,
    "FolderId" integer,
    "VocabularyId" integer,
    "MaxQuestions" integer DEFAULT 20 NOT NULL
);


--
-- Name: QuizSources_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."QuizSources_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: QuizSources_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."QuizSources_Id_seq" OWNED BY public."QuizSources"."Id";


--
-- Name: Quizzes; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Quizzes" (
    "Id" integer NOT NULL,
    "CreatorId" integer NOT NULL,
    "QuizModeId" integer NOT NULL,
    "Title" text NOT NULL,
    "Description" text,
    "TimeLimitInSeconds" integer DEFAULT 0 NOT NULL,
    "IsPublic" boolean DEFAULT true NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: Quizzes_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Quizzes_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Quizzes_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Quizzes_Id_seq" OWNED BY public."Quizzes"."Id";


--
-- Name: Radical; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Radical" (
    "Id" integer NOT NULL,
    "RadicalCharacter" character varying(10) NOT NULL,
    "RadicalName" text NOT NULL,
    "EnglishName" character varying(100),
    "Description" text
);


--
-- Name: Radical_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Radical_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Radical_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Radical_Id_seq" OWNED BY public."Radical"."Id";


--
-- Name: Role; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Role" (
    "Id" integer NOT NULL,
    "RoleName" character varying(50) NOT NULL,
    "Description" text
);


--
-- Name: Role_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Role_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Role_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Role_Id_seq" OWNED BY public."Role"."Id";


--
-- Name: SRSCards; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SRSCards" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "VocabularyId" integer,
    "KanjiId" integer,
    "BoxLevel" integer DEFAULT 1 NOT NULL,
    "EaseFactor" numeric(4,2) DEFAULT 2.50 NOT NULL,
    "IntervalDays" integer DEFAULT 0 NOT NULL,
    "Repetitions" integer DEFAULT 0 NOT NULL,
    "NextReviewDate" timestamp without time zone NOT NULL,
    "LastReviewedAt" timestamp without time zone,
    CONSTRAINT "CK_SRSCard_Target" CHECK (((("VocabularyId" IS NOT NULL) AND ("KanjiId" IS NULL)) OR (("VocabularyId" IS NULL) AND ("KanjiId" IS NOT NULL))))
);


--
-- Name: SRSCards_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."SRSCards_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: SRSCards_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."SRSCards_Id_seq" OWNED BY public."SRSCards"."Id";


--
-- Name: SRSReviewLogs; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SRSReviewLogs" (
    "Id" integer NOT NULL,
    "CardId" integer NOT NULL,
    "Rating" integer NOT NULL,
    "OldBoxLevel" integer NOT NULL,
    "NewBoxLevel" integer NOT NULL,
    "OldEaseFactor" numeric(4,2) NOT NULL,
    "NewEaseFactor" numeric(4,2) NOT NULL,
    "ReviewedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: SRSReviewLogs_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."SRSReviewLogs_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: SRSReviewLogs_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."SRSReviewLogs_Id_seq" OWNED BY public."SRSReviewLogs"."Id";


--
-- Name: SrsCardLessons; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SrsCardLessons" (
    "Id" bigint NOT NULL,
    "UserId" bigint NOT NULL,
    "CardId" bigint NOT NULL,
    "LessonItemId" bigint NOT NULL,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL
);


--
-- Name: SrsCardLessons_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."SrsCardLessons" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."SrsCardLessons_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: SystemExceptionLogs; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SystemExceptionLogs" (
    "Id" integer NOT NULL,
    "UserId" integer,
    "ExceptionType" character varying(250) NOT NULL,
    "ControllerAction" character varying(250),
    "Message" text NOT NULL,
    "StackTrace" text NOT NULL,
    "Timestamp" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: SystemExceptionLogs_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."SystemExceptionLogs_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: SystemExceptionLogs_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."SystemExceptionLogs_Id_seq" OWNED BY public."SystemExceptionLogs"."Id";


--
-- Name: Topics; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Topics" (
    "Id" bigint NOT NULL,
    "Title" text NOT NULL,
    "Description" text,
    "ImageUrl" text,
    "JlptLevel" integer,
    "IsPublished" boolean DEFAULT false NOT NULL,
    "CreatedBy" bigint,
    "CreatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "UpdatedAt" timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT "Topics_JlptLevel_check" CHECK ((("JlptLevel" >= 1) AND ("JlptLevel" <= 5))),
    CONSTRAINT "Topics_Title_check" CHECK ((char_length(TRIM(BOTH FROM "Title")) > 0))
);


--
-- Name: Topics_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."Topics" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Topics_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: UserActivityLogs; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."UserActivityLogs" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "Action" character varying(100) NOT NULL,
    "Description" text,
    "IpAddress" character varying(50),
    "UserAgent" character varying(500),
    "Timestamp" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: UserActivityLogs_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."UserActivityLogs_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: UserActivityLogs_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."UserActivityLogs_Id_seq" OWNED BY public."UserActivityLogs"."Id";


--
-- Name: UserLessonProgress; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."UserLessonProgress" (
    "Id" bigint NOT NULL,
    "UserId" bigint NOT NULL,
    "LessonId" bigint NOT NULL,
    "CompletedItemCount" integer DEFAULT 0 NOT NULL,
    "LastItemId" bigint,
    "StartedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "LastStudiedAt" timestamp with time zone DEFAULT now() NOT NULL,
    "CompletedAt" timestamp with time zone,
    CONSTRAINT "UserLessonProgress_CompletedItemCount_check" CHECK (("CompletedItemCount" >= 0))
);


--
-- Name: UserLessonProgress_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."UserLessonProgress" ALTER COLUMN "Id" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."UserLessonProgress_Id_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: UserQuizStats; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."UserQuizStats" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "TotalAttempts" integer DEFAULT 0 NOT NULL,
    "TotalCorrectAnswers" integer DEFAULT 0 NOT NULL,
    "TotalQuestionsAnswered" integer DEFAULT 0 NOT NULL,
    "AverageAccuracy" numeric(5,2) DEFAULT 0.00 NOT NULL
);


--
-- Name: UserQuizStats_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."UserQuizStats_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: UserQuizStats_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."UserQuizStats_Id_seq" OWNED BY public."UserQuizStats"."Id";


--
-- Name: User_Role; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."User_Role" (
    "UserId" integer NOT NULL,
    "RoleId" integer NOT NULL
);


--
-- Name: Users; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Users" (
    "Id" integer NOT NULL,
    "Username" character varying(50) NOT NULL,
    "PasswordHash" text NOT NULL,
    "Email" character varying(100) NOT NULL,
    "FullName" text,
    "AvatarUrl" character varying(500),
    "IsActive" boolean DEFAULT true NOT NULL,
    "IsVerified" boolean DEFAULT false NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL,
    "UpdatedAt" timestamp without time zone
);


--
-- Name: Users_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Users_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Users_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Users_Id_seq" OWNED BY public."Users"."Id";


--
-- Name: Vocabularies; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Vocabularies" (
    "Id" integer NOT NULL,
    "FolderId" integer NOT NULL,
    "LanguageId" integer NOT NULL,
    "Word" text NOT NULL,
    "Pronunciation" text,
    "Meaning" text NOT NULL,
    "SpecificData" jsonb,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: Vocabularies_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."Vocabularies_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: Vocabularies_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."Vocabularies_Id_seq" OWNED BY public."Vocabularies"."Id";


--
-- Name: VocabularyBookmarks; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."VocabularyBookmarks" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "VocabularyId" integer NOT NULL,
    "IsPinned" boolean DEFAULT true NOT NULL,
    "PinnedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: VocabularyBookmarks_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."VocabularyBookmarks_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: VocabularyBookmarks_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."VocabularyBookmarks_Id_seq" OWNED BY public."VocabularyBookmarks"."Id";


--
-- Name: VocabularyFolder; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."VocabularyFolder" (
    "Id" integer NOT NULL,
    "UserId" integer NOT NULL,
    "FolderName" text NOT NULL,
    "Description" text,
    "IsPublic" boolean DEFAULT false NOT NULL,
    "CreatedAt" timestamp without time zone DEFAULT now() NOT NULL
);


--
-- Name: VocabularyFolder_Id_seq; Type: SEQUENCE; Schema: public; Owner: -
--

CREATE SEQUENCE public."VocabularyFolder_Id_seq"
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


--
-- Name: VocabularyFolder_Id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: -
--

ALTER SEQUENCE public."VocabularyFolder_Id_seq" OWNED BY public."VocabularyFolder"."Id";


--
-- Name: Comments Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments" ALTER COLUMN "Id" SET DEFAULT nextval('public."Comments_Id_seq"'::regclass);


--
-- Name: Kanji Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji" ALTER COLUMN "Id" SET DEFAULT nextval('public."Kanji_Id_seq"'::regclass);


--
-- Name: KanjiBookmarks Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks" ALTER COLUMN "Id" SET DEFAULT nextval('public."KanjiBookmarks_Id_seq"'::regclass);


--
-- Name: Languages Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Languages" ALTER COLUMN "Id" SET DEFAULT nextval('public."Languages_Id_seq"'::regclass);


--
-- Name: LearningStat Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat" ALTER COLUMN "Id" SET DEFAULT nextval('public."LearningStat_Id_seq"'::regclass);


--
-- Name: Notification Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Notification" ALTER COLUMN "Id" SET DEFAULT nextval('public."Notification_Id_seq"'::regclass);


--
-- Name: OtpCodes Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OtpCodes" ALTER COLUMN "Id" SET DEFAULT nextval('public."OtpCodes_Id_seq"'::regclass);


--
-- Name: PostComments Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments" ALTER COLUMN "Id" SET DEFAULT nextval('public."PostComments_Id_seq"'::regclass);


--
-- Name: Posts Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts" ALTER COLUMN "Id" SET DEFAULT nextval('public."Posts_Id_seq"'::regclass);


--
-- Name: QuizAttempts Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts" ALTER COLUMN "Id" SET DEFAULT nextval('public."QuizAttempts_Id_seq"'::regclass);


--
-- Name: QuizModes Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizModes" ALTER COLUMN "Id" SET DEFAULT nextval('public."QuizModes_Id_seq"'::regclass);


--
-- Name: QuizQuestions Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizQuestions" ALTER COLUMN "Id" SET DEFAULT nextval('public."QuizQuestions_Id_seq"'::regclass);


--
-- Name: QuizSources Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizSources" ALTER COLUMN "Id" SET DEFAULT nextval('public."QuizSources_Id_seq"'::regclass);


--
-- Name: Quizzes Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes" ALTER COLUMN "Id" SET DEFAULT nextval('public."Quizzes_Id_seq"'::regclass);


--
-- Name: Radical Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Radical" ALTER COLUMN "Id" SET DEFAULT nextval('public."Radical_Id_seq"'::regclass);


--
-- Name: Role Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Role" ALTER COLUMN "Id" SET DEFAULT nextval('public."Role_Id_seq"'::regclass);


--
-- Name: SRSCards Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards" ALTER COLUMN "Id" SET DEFAULT nextval('public."SRSCards_Id_seq"'::regclass);


--
-- Name: SRSReviewLogs Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSReviewLogs" ALTER COLUMN "Id" SET DEFAULT nextval('public."SRSReviewLogs_Id_seq"'::regclass);


--
-- Name: SystemExceptionLogs Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SystemExceptionLogs" ALTER COLUMN "Id" SET DEFAULT nextval('public."SystemExceptionLogs_Id_seq"'::regclass);


--
-- Name: UserActivityLogs Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserActivityLogs" ALTER COLUMN "Id" SET DEFAULT nextval('public."UserActivityLogs_Id_seq"'::regclass);


--
-- Name: UserQuizStats Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats" ALTER COLUMN "Id" SET DEFAULT nextval('public."UserQuizStats_Id_seq"'::regclass);


--
-- Name: Users Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users" ALTER COLUMN "Id" SET DEFAULT nextval('public."Users_Id_seq"'::regclass);


--
-- Name: Vocabularies Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies" ALTER COLUMN "Id" SET DEFAULT nextval('public."Vocabularies_Id_seq"'::regclass);


--
-- Name: VocabularyBookmarks Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks" ALTER COLUMN "Id" SET DEFAULT nextval('public."VocabularyBookmarks_Id_seq"'::regclass);


--
-- Name: VocabularyFolder Id; Type: DEFAULT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyFolder" ALTER COLUMN "Id" SET DEFAULT nextval('public."VocabularyFolder_Id_seq"'::regclass);


--
-- Name: Comments Comments_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_pkey" PRIMARY KEY ("Id");


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttemptAnswers"
    ADD CONSTRAINT "ExamAttemptAnswers_pkey" PRIMARY KEY ("Id");


--
-- Name: ExamAttempts ExamAttempts_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttempts"
    ADD CONSTRAINT "ExamAttempts_pkey" PRIMARY KEY ("Id");


--
-- Name: ExamQuestions ExamQuestions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamQuestions"
    ADD CONSTRAINT "ExamQuestions_pkey" PRIMARY KEY ("Id");


--
-- Name: Exams Exams_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Exams"
    ADD CONSTRAINT "Exams_pkey" PRIMARY KEY ("Id");


--
-- Name: GrammarExamples GrammarExamples_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."GrammarExamples"
    ADD CONSTRAINT "GrammarExamples_pkey" PRIMARY KEY ("Id");


--
-- Name: GrammarPoints GrammarPoints_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."GrammarPoints"
    ADD CONSTRAINT "GrammarPoints_pkey" PRIMARY KEY ("Id");


--
-- Name: KanjiBookmarks KanjiBookmarks_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "KanjiBookmarks_pkey" PRIMARY KEY ("Id");


--
-- Name: KanjiComponents KanjiComponents_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiComponents"
    ADD CONSTRAINT "KanjiComponents_pkey" PRIMARY KEY ("VocabularyId", "KanjiId");


--
-- Name: KanjiStructures KanjiStructures_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiStructures"
    ADD CONSTRAINT "KanjiStructures_pkey" PRIMARY KEY ("ParentKanjiId", "ChildKanjiId");


--
-- Name: Kanji Kanji_Character_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji"
    ADD CONSTRAINT "Kanji_Character_key" UNIQUE ("Character");


--
-- Name: Kanji Kanji_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji"
    ADD CONSTRAINT "Kanji_pkey" PRIMARY KEY ("Id");


--
-- Name: KnowledgeSkills KnowledgeSkills_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KnowledgeSkills"
    ADD CONSTRAINT "KnowledgeSkills_pkey" PRIMARY KEY ("Code");


--
-- Name: Languages Languages_LanguageCode_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Languages"
    ADD CONSTRAINT "Languages_LanguageCode_key" UNIQUE ("LanguageCode");


--
-- Name: Languages Languages_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Languages"
    ADD CONSTRAINT "Languages_pkey" PRIMARY KEY ("Id");


--
-- Name: LearningEvidence LearningEvidence_UserId_SessionKey_SkillCode_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_UserId_SessionKey_SkillCode_key" UNIQUE ("UserId", "SessionKey", "SkillCode");


--
-- Name: LearningEvidence LearningEvidence_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_pkey" PRIMARY KEY ("Id");


--
-- Name: LearningStat LearningStat_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat"
    ADD CONSTRAINT "LearningStat_pkey" PRIMARY KEY ("Id");


--
-- Name: LessonItems LessonItems_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_pkey" PRIMARY KEY ("Id");


--
-- Name: Lessons Lessons_TopicId_OrderIndex_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Lessons"
    ADD CONSTRAINT "Lessons_TopicId_OrderIndex_key" UNIQUE ("TopicId", "OrderIndex");


--
-- Name: Lessons Lessons_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Lessons"
    ADD CONSTRAINT "Lessons_pkey" PRIMARY KEY ("Id");


--
-- Name: MinigameSessions MinigameSessions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."MinigameSessions"
    ADD CONSTRAINT "MinigameSessions_pkey" PRIMARY KEY ("Id");


--
-- Name: Notification Notification_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Notification"
    ADD CONSTRAINT "Notification_pkey" PRIMARY KEY ("Id");


--
-- Name: OtpCodes OtpCodes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OtpCodes"
    ADD CONSTRAINT "OtpCodes_pkey" PRIMARY KEY ("Id");


--
-- Name: PostComments PostComments_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_pkey" PRIMARY KEY ("Id");


--
-- Name: Posts Posts_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts"
    ADD CONSTRAINT "Posts_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizAttempts QuizAttempts_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts"
    ADD CONSTRAINT "QuizAttempts_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizModes QuizModes_ModeCode_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizModes"
    ADD CONSTRAINT "QuizModes_ModeCode_key" UNIQUE ("ModeCode");


--
-- Name: QuizModes QuizModes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizModes"
    ADD CONSTRAINT "QuizModes_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizQuestions QuizQuestions_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizQuestions"
    ADD CONSTRAINT "QuizQuestions_pkey" PRIMARY KEY ("Id");


--
-- Name: QuizSources QuizSources_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizSources"
    ADD CONSTRAINT "QuizSources_pkey" PRIMARY KEY ("Id");


--
-- Name: Quizzes Quizzes_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes"
    ADD CONSTRAINT "Quizzes_pkey" PRIMARY KEY ("Id");


--
-- Name: Radical Radical_RadicalCharacter_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Radical"
    ADD CONSTRAINT "Radical_RadicalCharacter_key" UNIQUE ("RadicalCharacter");


--
-- Name: Radical Radical_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Radical"
    ADD CONSTRAINT "Radical_pkey" PRIMARY KEY ("Id");


--
-- Name: Role Role_RoleName_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_RoleName_key" UNIQUE ("RoleName");


--
-- Name: Role Role_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Role"
    ADD CONSTRAINT "Role_pkey" PRIMARY KEY ("Id");


--
-- Name: SRSCards SRSCards_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "SRSCards_pkey" PRIMARY KEY ("Id");


--
-- Name: SRSReviewLogs SRSReviewLogs_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSReviewLogs"
    ADD CONSTRAINT "SRSReviewLogs_pkey" PRIMARY KEY ("Id");


--
-- Name: SrsCardLessons SrsCardLessons_UserId_LessonItemId_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_UserId_LessonItemId_key" UNIQUE ("UserId", "LessonItemId");


--
-- Name: SrsCardLessons SrsCardLessons_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_pkey" PRIMARY KEY ("Id");


--
-- Name: SystemExceptionLogs SystemExceptionLogs_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SystemExceptionLogs"
    ADD CONSTRAINT "SystemExceptionLogs_pkey" PRIMARY KEY ("Id");


--
-- Name: Topics Topics_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Topics"
    ADD CONSTRAINT "Topics_pkey" PRIMARY KEY ("Id");


--
-- Name: KanjiBookmarks UQ_KanjiBookmark; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "UQ_KanjiBookmark" UNIQUE ("UserId", "KanjiId");


--
-- Name: LearningStat UQ_LearningStat_User_Date; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat"
    ADD CONSTRAINT "UQ_LearningStat_User_Date" UNIQUE ("UserId", "Date");


--
-- Name: SRSCards UQ_SRS_User_Kanji; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "UQ_SRS_User_Kanji" UNIQUE ("UserId", "KanjiId");


--
-- Name: SRSCards UQ_SRS_User_Vocab; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "UQ_SRS_User_Vocab" UNIQUE ("UserId", "VocabularyId");


--
-- Name: VocabularyBookmarks UQ_VocabBookmark; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "UQ_VocabBookmark" UNIQUE ("UserId", "VocabularyId");


--
-- Name: UserActivityLogs UserActivityLogs_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserActivityLogs"
    ADD CONSTRAINT "UserActivityLogs_pkey" PRIMARY KEY ("Id");


--
-- Name: UserLessonProgress UserLessonProgress_UserId_LessonId_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_UserId_LessonId_key" UNIQUE ("UserId", "LessonId");


--
-- Name: UserLessonProgress UserLessonProgress_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_pkey" PRIMARY KEY ("Id");


--
-- Name: UserQuizStats UserQuizStats_UserId_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats"
    ADD CONSTRAINT "UserQuizStats_UserId_key" UNIQUE ("UserId");


--
-- Name: UserQuizStats UserQuizStats_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats"
    ADD CONSTRAINT "UserQuizStats_pkey" PRIMARY KEY ("Id");


--
-- Name: User_Role User_Role_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."User_Role"
    ADD CONSTRAINT "User_Role_pkey" PRIMARY KEY ("UserId", "RoleId");


--
-- Name: Users Users_Email_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_Email_key" UNIQUE ("Email");


--
-- Name: Users Users_Username_key; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_Username_key" UNIQUE ("Username");


--
-- Name: Users Users_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "Users_pkey" PRIMARY KEY ("Id");


--
-- Name: Vocabularies Vocabularies_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies"
    ADD CONSTRAINT "Vocabularies_pkey" PRIMARY KEY ("Id");


--
-- Name: VocabularyBookmarks VocabularyBookmarks_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "VocabularyBookmarks_pkey" PRIMARY KEY ("Id");


--
-- Name: VocabularyFolder VocabularyFolder_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyFolder"
    ADD CONSTRAINT "VocabularyFolder_pkey" PRIMARY KEY ("Id");


--
-- Name: IX_QuizAttempts_Leaderboard; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_QuizAttempts_Leaderboard" ON public."QuizAttempts" USING btree ("QuizId", "AccuracyPercentage" DESC, "TimeSpentInSeconds");


--
-- Name: IX_QuizQuestions_OptionsJson; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_QuizQuestions_OptionsJson" ON public."QuizQuestions" USING gin ("OptionsJson");


--
-- Name: IX_Vocabularies_SpecificData; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Vocabularies_SpecificData" ON public."Vocabularies" USING gin ("SpecificData");


--
-- Name: idx_comments_kanji; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_comments_kanji ON public."Comments" USING btree ("KanjiId");


--
-- Name: idx_comments_vocabulary; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_comments_vocabulary ON public."Comments" USING btree ("VocabularyId");


--
-- Name: idx_exam_attempt_answers_attempt; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_attempt_answers_attempt ON public."ExamAttemptAnswers" USING btree ("AttemptId");


--
-- Name: idx_exam_attempts_exam; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_attempts_exam ON public."ExamAttempts" USING btree ("ExamId");


--
-- Name: idx_exam_attempts_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_attempts_user ON public."ExamAttempts" USING btree ("UserId");


--
-- Name: idx_exam_questions_exam; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exam_questions_exam ON public."ExamQuestions" USING btree ("ExamId");


--
-- Name: idx_exams_creator; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exams_creator ON public."Exams" USING btree ("CreatorId");


--
-- Name: idx_exams_public; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_exams_public ON public."Exams" USING btree ("IsPublic", "IsDeleted");


--
-- Name: idx_grammar_examples_grammar; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_grammar_examples_grammar ON public."GrammarExamples" USING btree ("GrammarId");


--
-- Name: idx_grammar_points_deleted; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_grammar_points_deleted ON public."GrammarPoints" USING btree ("IsDeleted");


--
-- Name: idx_grammar_points_jlpt; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_grammar_points_jlpt ON public."GrammarPoints" USING btree ("JlptLevel");


--
-- Name: idx_learning_evidence_attempt; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_learning_evidence_attempt ON public."LearningEvidence" USING btree ("SourceAttemptId") WHERE ("SourceAttemptId" IS NOT NULL);


--
-- Name: idx_learning_evidence_user_skill; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_learning_evidence_user_skill ON public."LearningEvidence" USING btree ("UserId", "SkillCode", "OccurredAt" DESC);


--
-- Name: idx_learning_evidence_user_time; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_learning_evidence_user_time ON public."LearningEvidence" USING btree ("UserId", "OccurredAt" DESC);


--
-- Name: idx_lesson_items_lesson; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_lesson_items_lesson ON public."LessonItems" USING btree ("LessonId", "OrderIndex");


--
-- Name: idx_lessons_topic; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_lessons_topic ON public."Lessons" USING btree ("TopicId", "OrderIndex");


--
-- Name: idx_minigame_sessions_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_minigame_sessions_user ON public."MinigameSessions" USING btree ("UserId", "CreatedAt" DESC);


--
-- Name: idx_progress_user; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_progress_user ON public."UserLessonProgress" USING btree ("UserId", "LessonId");


--
-- Name: idx_srs_card_lessons_lesson_item; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX idx_srs_card_lessons_lesson_item ON public."SrsCardLessons" USING btree ("LessonItemId");


--
-- Name: uq_lesson_items_kanji; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX uq_lesson_items_kanji ON public."LessonItems" USING btree ("LessonId", "KanjiId") WHERE ("KanjiId" IS NOT NULL);


--
-- Name: uq_lesson_items_vocabulary; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX uq_lesson_items_vocabulary ON public."LessonItems" USING btree ("LessonId", "VocabularyId") WHERE ("VocabularyId" IS NOT NULL);


--
-- Name: LessonItems sync_learned_folder_lesson_progress_after_import; Type: TRIGGER; Schema: public; Owner: -
--

CREATE TRIGGER sync_learned_folder_lesson_progress_after_import AFTER INSERT OR UPDATE OF "LessonId", "SourceFolderId" ON public."LessonItems" FOR EACH ROW EXECUTE FUNCTION public.sync_learned_folder_lesson_progress();


--
-- Name: Comments Comments_KanjiId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_KanjiId_fkey" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE CASCADE;


--
-- Name: Comments Comments_VocabularyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "Comments_VocabularyId_fkey" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_AttemptId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttemptAnswers"
    ADD CONSTRAINT "ExamAttemptAnswers_AttemptId_fkey" FOREIGN KEY ("AttemptId") REFERENCES public."ExamAttempts"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_QuestionId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttemptAnswers"
    ADD CONSTRAINT "ExamAttemptAnswers_QuestionId_fkey" FOREIGN KEY ("QuestionId") REFERENCES public."ExamQuestions"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttempts ExamAttempts_ExamId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttempts"
    ADD CONSTRAINT "ExamAttempts_ExamId_fkey" FOREIGN KEY ("ExamId") REFERENCES public."Exams"("Id") ON DELETE CASCADE;


--
-- Name: ExamAttempts ExamAttempts_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamAttempts"
    ADD CONSTRAINT "ExamAttempts_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: ExamQuestions ExamQuestions_ExamId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ExamQuestions"
    ADD CONSTRAINT "ExamQuestions_ExamId_fkey" FOREIGN KEY ("ExamId") REFERENCES public."Exams"("Id") ON DELETE CASCADE;


--
-- Name: Exams Exams_CreatorId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Exams"
    ADD CONSTRAINT "Exams_CreatorId_fkey" FOREIGN KEY ("CreatorId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: UserActivityLogs FK_ActivityLogs_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserActivityLogs"
    ADD CONSTRAINT "FK_ActivityLogs_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Comments FK_Comments_Posts; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "FK_Comments_Posts" FOREIGN KEY ("PostId") REFERENCES public."Posts"("Id") ON DELETE CASCADE;


--
-- Name: Comments FK_Comments_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Comments"
    ADD CONSTRAINT "FK_Comments_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: SystemExceptionLogs FK_ExceptionLogs_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SystemExceptionLogs"
    ADD CONSTRAINT "FK_ExceptionLogs_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE SET NULL;


--
-- Name: KanjiBookmarks FK_KanjiBookmark_Kanji; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "FK_KanjiBookmark_Kanji" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE CASCADE;


--
-- Name: KanjiBookmarks FK_KanjiBookmark_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiBookmarks"
    ADD CONSTRAINT "FK_KanjiBookmark_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: KanjiComponents FK_KanjiComp_Kanji; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiComponents"
    ADD CONSTRAINT "FK_KanjiComp_Kanji" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id");


--
-- Name: KanjiComponents FK_KanjiComp_Vocab; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiComponents"
    ADD CONSTRAINT "FK_KanjiComp_Vocab" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE CASCADE;


--
-- Name: KanjiStructures FK_KanjiStruct_Child; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiStructures"
    ADD CONSTRAINT "FK_KanjiStruct_Child" FOREIGN KEY ("ChildKanjiId") REFERENCES public."Kanji"("Id");


--
-- Name: KanjiStructures FK_KanjiStruct_Parent; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KanjiStructures"
    ADD CONSTRAINT "FK_KanjiStruct_Parent" FOREIGN KEY ("ParentKanjiId") REFERENCES public."Kanji"("Id");


--
-- Name: Kanji FK_Kanji_Radical; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Kanji"
    ADD CONSTRAINT "FK_Kanji_Radical" FOREIGN KEY ("RadicalId") REFERENCES public."Radical"("Id") ON DELETE SET NULL;


--
-- Name: LearningStat FK_LearningStat_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningStat"
    ADD CONSTRAINT "FK_LearningStat_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Notification FK_Notification_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Notification"
    ADD CONSTRAINT "FK_Notification_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: OtpCodes FK_OtpCodes_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OtpCodes"
    ADD CONSTRAINT "FK_OtpCodes_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Posts FK_Posts_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts"
    ADD CONSTRAINT "FK_Posts_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: QuizAttempts FK_QuizAttempts_Quizzes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts"
    ADD CONSTRAINT "FK_QuizAttempts_Quizzes" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id") ON DELETE CASCADE;


--
-- Name: QuizAttempts FK_QuizAttempts_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizAttempts"
    ADD CONSTRAINT "FK_QuizAttempts_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: QuizQuestions FK_QuizQuestions_Quizzes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizQuestions"
    ADD CONSTRAINT "FK_QuizQuestions_Quizzes" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id") ON DELETE CASCADE;


--
-- Name: QuizSources FK_QuizSources_Quizzes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."QuizSources"
    ADD CONSTRAINT "FK_QuizSources_Quizzes" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id") ON DELETE CASCADE;


--
-- Name: Quizzes FK_Quizzes_Modes; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes"
    ADD CONSTRAINT "FK_Quizzes_Modes" FOREIGN KEY ("QuizModeId") REFERENCES public."QuizModes"("Id");


--
-- Name: Quizzes FK_Quizzes_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Quizzes"
    ADD CONSTRAINT "FK_Quizzes_Users" FOREIGN KEY ("CreatorId") REFERENCES public."Users"("Id");


--
-- Name: SRSCards FK_SRSCards_Kanji; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "FK_SRSCards_Kanji" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE SET NULL;


--
-- Name: SRSCards FK_SRSCards_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "FK_SRSCards_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: SRSCards FK_SRSCards_Vocab; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSCards"
    ADD CONSTRAINT "FK_SRSCards_Vocab" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE SET NULL;


--
-- Name: SRSReviewLogs FK_SRSLogs_Cards; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SRSReviewLogs"
    ADD CONSTRAINT "FK_SRSLogs_Cards" FOREIGN KEY ("CardId") REFERENCES public."SRSCards"("Id") ON DELETE CASCADE;


--
-- Name: UserQuizStats FK_UserQuizStats_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserQuizStats"
    ADD CONSTRAINT "FK_UserQuizStats_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: User_Role FK_UserRole_Role; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."User_Role"
    ADD CONSTRAINT "FK_UserRole_Role" FOREIGN KEY ("RoleId") REFERENCES public."Role"("Id") ON DELETE CASCADE;


--
-- Name: User_Role FK_UserRole_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."User_Role"
    ADD CONSTRAINT "FK_UserRole_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: VocabularyBookmarks FK_VocabBookmark_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "FK_VocabBookmark_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id");


--
-- Name: VocabularyBookmarks FK_VocabBookmark_Vocab; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyBookmarks"
    ADD CONSTRAINT "FK_VocabBookmark_Vocab" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE CASCADE;


--
-- Name: VocabularyFolder FK_VocabFolder_Users; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."VocabularyFolder"
    ADD CONSTRAINT "FK_VocabFolder_Users" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Vocabularies FK_Vocabularies_Folder; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies"
    ADD CONSTRAINT "FK_Vocabularies_Folder" FOREIGN KEY ("FolderId") REFERENCES public."VocabularyFolder"("Id") ON DELETE CASCADE;


--
-- Name: Vocabularies FK_Vocabularies_Languages; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Vocabularies"
    ADD CONSTRAINT "FK_Vocabularies_Languages" FOREIGN KEY ("LanguageId") REFERENCES public."Languages"("Id");


--
-- Name: GrammarExamples GrammarExamples_GrammarId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."GrammarExamples"
    ADD CONSTRAINT "GrammarExamples_GrammarId_fkey" FOREIGN KEY ("GrammarId") REFERENCES public."GrammarPoints"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_KanjiId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_KanjiId_fkey" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE SET NULL;


--
-- Name: LearningEvidence LearningEvidence_SkillCode_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SkillCode_fkey" FOREIGN KEY ("SkillCode") REFERENCES public."KnowledgeSkills"("Code") ON DELETE RESTRICT;


--
-- Name: LearningEvidence LearningEvidence_SourceAttemptId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SourceAttemptId_fkey" FOREIGN KEY ("SourceAttemptId") REFERENCES public."ExamAttempts"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_SourceCardId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SourceCardId_fkey" FOREIGN KEY ("SourceCardId") REFERENCES public."SRSCards"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_SourceQuestionId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_SourceQuestionId_fkey" FOREIGN KEY ("SourceQuestionId") REFERENCES public."ExamQuestions"("Id") ON DELETE SET NULL;


--
-- Name: LearningEvidence LearningEvidence_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: LearningEvidence LearningEvidence_VocabularyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LearningEvidence"
    ADD CONSTRAINT "LearningEvidence_VocabularyId_fkey" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE SET NULL;


--
-- Name: LessonItems LessonItems_KanjiId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_KanjiId_fkey" FOREIGN KEY ("KanjiId") REFERENCES public."Kanji"("Id") ON DELETE RESTRICT;


--
-- Name: LessonItems LessonItems_LessonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_LessonId_fkey" FOREIGN KEY ("LessonId") REFERENCES public."Lessons"("Id") ON DELETE CASCADE;


--
-- Name: LessonItems LessonItems_SourceFolderId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_SourceFolderId_fkey" FOREIGN KEY ("SourceFolderId") REFERENCES public."VocabularyFolder"("Id") ON DELETE SET NULL;


--
-- Name: LessonItems LessonItems_VocabularyId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."LessonItems"
    ADD CONSTRAINT "LessonItems_VocabularyId_fkey" FOREIGN KEY ("VocabularyId") REFERENCES public."Vocabularies"("Id") ON DELETE RESTRICT;


--
-- Name: Lessons Lessons_TopicId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Lessons"
    ADD CONSTRAINT "Lessons_TopicId_fkey" FOREIGN KEY ("TopicId") REFERENCES public."Topics"("Id") ON DELETE CASCADE;


--
-- Name: MinigameSessions MinigameSessions_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."MinigameSessions"
    ADD CONSTRAINT "MinigameSessions_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: PostComments PostComments_ParentCommentId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_ParentCommentId_fkey" FOREIGN KEY ("ParentCommentId") REFERENCES public."PostComments"("Id") ON DELETE CASCADE;


--
-- Name: PostComments PostComments_PostId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_PostId_fkey" FOREIGN KEY ("PostId") REFERENCES public."Posts"("Id") ON DELETE CASCADE;


--
-- Name: PostComments PostComments_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PostComments"
    ADD CONSTRAINT "PostComments_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Posts Posts_QuizId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Posts"
    ADD CONSTRAINT "Posts_QuizId_fkey" FOREIGN KEY ("QuizId") REFERENCES public."Quizzes"("Id");


--
-- Name: SrsCardLessons SrsCardLessons_CardId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_CardId_fkey" FOREIGN KEY ("CardId") REFERENCES public."SRSCards"("Id") ON DELETE CASCADE;


--
-- Name: SrsCardLessons SrsCardLessons_LessonItemId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_LessonItemId_fkey" FOREIGN KEY ("LessonItemId") REFERENCES public."LessonItems"("Id") ON DELETE CASCADE;


--
-- Name: SrsCardLessons SrsCardLessons_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SrsCardLessons"
    ADD CONSTRAINT "SrsCardLessons_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Topics Topics_CreatedBy_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Topics"
    ADD CONSTRAINT "Topics_CreatedBy_fkey" FOREIGN KEY ("CreatedBy") REFERENCES public."Users"("Id") ON DELETE SET NULL;


--
-- Name: UserLessonProgress UserLessonProgress_LastItemId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_LastItemId_fkey" FOREIGN KEY ("LastItemId") REFERENCES public."LessonItems"("Id") ON DELETE SET NULL;


--
-- Name: UserLessonProgress UserLessonProgress_LessonId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_LessonId_fkey" FOREIGN KEY ("LessonId") REFERENCES public."Lessons"("Id") ON DELETE CASCADE;


--
-- Name: UserLessonProgress UserLessonProgress_UserId_fkey; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserLessonProgress"
    ADD CONSTRAINT "UserLessonProgress_UserId_fkey" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Comments Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Comments" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Kanji Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Kanji" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: KanjiBookmarks Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."KanjiBookmarks" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: KanjiComponents Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."KanjiComponents" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: KanjiStructures Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."KanjiStructures" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Languages Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Languages" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: LearningStat Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."LearningStat" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Notification Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Notification" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: OtpCodes Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."OtpCodes" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Posts Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Posts" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: QuizAttempts Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."QuizAttempts" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: QuizModes Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."QuizModes" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: QuizQuestions Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."QuizQuestions" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: QuizSources Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."QuizSources" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Quizzes Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Quizzes" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Radical Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Radical" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Role Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Role" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: SRSCards Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."SRSCards" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: SRSReviewLogs Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."SRSReviewLogs" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: SystemExceptionLogs Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."SystemExceptionLogs" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: UserActivityLogs Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."UserActivityLogs" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: UserQuizStats Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."UserQuizStats" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: User_Role Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."User_Role" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Users Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Users" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Vocabularies Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."Vocabularies" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: VocabularyBookmarks Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."VocabularyBookmarks" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: VocabularyFolder Allow all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Allow all" ON public."VocabularyFolder" TO authenticated, anon, service_role USING (true) WITH CHECK (true);


--
-- Name: Comments; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Comments" ENABLE ROW LEVEL SECURITY;

--
-- Name: Comments Comments_delete_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Comments_delete_owner" ON public."Comments" FOR DELETE USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: Comments Comments_insert_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Comments_insert_owner" ON public."Comments" FOR INSERT WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: Comments Comments_select_all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Comments_select_all" ON public."Comments" FOR SELECT USING (true);


--
-- Name: Comments Comments_update_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Comments_update_owner" ON public."Comments" FOR UPDATE USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: ExamAttemptAnswers; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."ExamAttemptAnswers" ENABLE ROW LEVEL SECURITY;

--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_insert_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamAttemptAnswers_insert_owner" ON public."ExamAttemptAnswers" FOR INSERT WITH CHECK (("AttemptId" IN ( SELECT "ExamAttempts"."Id"
   FROM public."ExamAttempts"
  WHERE ("ExamAttempts"."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))))));


--
-- Name: ExamAttemptAnswers ExamAttemptAnswers_select_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamAttemptAnswers_select_owner" ON public."ExamAttemptAnswers" FOR SELECT USING (("AttemptId" IN ( SELECT "ExamAttempts"."Id"
   FROM public."ExamAttempts"
  WHERE ("ExamAttempts"."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))))));


--
-- Name: ExamAttempts; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."ExamAttempts" ENABLE ROW LEVEL SECURITY;

--
-- Name: ExamAttempts ExamAttempts_insert_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamAttempts_insert_owner" ON public."ExamAttempts" FOR INSERT WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: ExamAttempts ExamAttempts_select_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamAttempts_select_owner" ON public."ExamAttempts" FOR SELECT USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: ExamQuestions; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."ExamQuestions" ENABLE ROW LEVEL SECURITY;

--
-- Name: ExamQuestions ExamQuestions_delete; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamQuestions_delete" ON public."ExamQuestions" FOR DELETE USING ((("ExamId" IN ( SELECT "Exams"."Id"
   FROM public."Exams"
  WHERE ("Exams"."CreatorId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: ExamQuestions ExamQuestions_insert; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamQuestions_insert" ON public."ExamQuestions" FOR INSERT WITH CHECK ((("ExamId" IN ( SELECT "Exams"."Id"
   FROM public."Exams"
  WHERE ("Exams"."CreatorId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: ExamQuestions ExamQuestions_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamQuestions_select" ON public."ExamQuestions" FOR SELECT USING ((("ExamId" IN ( SELECT "Exams"."Id"
   FROM public."Exams"
  WHERE ((("Exams"."IsPublic" = true) AND ("Exams"."IsDeleted" = false)) OR ("Exams"."CreatorId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text))))))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: ExamQuestions ExamQuestions_update; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "ExamQuestions_update" ON public."ExamQuestions" FOR UPDATE USING ((("ExamId" IN ( SELECT "Exams"."Id"
   FROM public."Exams"
  WHERE ("Exams"."CreatorId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: Exams; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Exams" ENABLE ROW LEVEL SECURITY;

--
-- Name: Exams Exams_delete_owner_or_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Exams_delete_owner_or_admin" ON public."Exams" FOR DELETE USING ((("CreatorId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: Exams Exams_insert_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Exams_insert_owner" ON public."Exams" FOR INSERT WITH CHECK (("CreatorId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: Exams Exams_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Exams_select" ON public."Exams" FOR SELECT USING (((("IsPublic" = true) AND ("IsDeleted" = false)) OR ("CreatorId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: Exams Exams_update_owner_or_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Exams_update_owner_or_admin" ON public."Exams" FOR UPDATE USING ((("CreatorId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: GrammarExamples; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."GrammarExamples" ENABLE ROW LEVEL SECURITY;

--
-- Name: GrammarExamples GrammarExamples_delete_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarExamples_delete_admin" ON public."GrammarExamples" FOR DELETE USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: GrammarExamples GrammarExamples_insert_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarExamples_insert_admin" ON public."GrammarExamples" FOR INSERT WITH CHECK ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: GrammarExamples GrammarExamples_select_public; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarExamples_select_public" ON public."GrammarExamples" FOR SELECT USING ((("GrammarId" IN ( SELECT "GrammarPoints"."Id"
   FROM public."GrammarPoints"
  WHERE ("GrammarPoints"."IsDeleted" = false))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: GrammarExamples GrammarExamples_update_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarExamples_update_admin" ON public."GrammarExamples" FOR UPDATE USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: GrammarPoints; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."GrammarPoints" ENABLE ROW LEVEL SECURITY;

--
-- Name: GrammarPoints GrammarPoints_delete_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarPoints_delete_admin" ON public."GrammarPoints" FOR DELETE USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: GrammarPoints GrammarPoints_insert_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarPoints_insert_admin" ON public."GrammarPoints" FOR INSERT WITH CHECK ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: GrammarPoints GrammarPoints_select_public; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarPoints_select_public" ON public."GrammarPoints" FOR SELECT USING ((("IsDeleted" = false) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: GrammarPoints GrammarPoints_update_admin; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "GrammarPoints_update_admin" ON public."GrammarPoints" FOR UPDATE USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: Kanji; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Kanji" ENABLE ROW LEVEL SECURITY;

--
-- Name: KanjiBookmarks; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."KanjiBookmarks" ENABLE ROW LEVEL SECURITY;

--
-- Name: KanjiComponents; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."KanjiComponents" ENABLE ROW LEVEL SECURITY;

--
-- Name: KanjiStructures; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."KanjiStructures" ENABLE ROW LEVEL SECURITY;

--
-- Name: KnowledgeSkills; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."KnowledgeSkills" ENABLE ROW LEVEL SECURITY;

--
-- Name: KnowledgeSkills KnowledgeSkills_read; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "KnowledgeSkills_read" ON public."KnowledgeSkills" FOR SELECT USING (true);


--
-- Name: Languages; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Languages" ENABLE ROW LEVEL SECURITY;

--
-- Name: LearningEvidence; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."LearningEvidence" ENABLE ROW LEVEL SECURITY;

--
-- Name: LearningEvidence LearningEvidence_owner_delete; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "LearningEvidence_owner_delete" ON public."LearningEvidence" FOR DELETE USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: LearningEvidence LearningEvidence_owner_insert; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "LearningEvidence_owner_insert" ON public."LearningEvidence" FOR INSERT WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: LearningEvidence LearningEvidence_owner_read; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "LearningEvidence_owner_read" ON public."LearningEvidence" FOR SELECT USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: LearningStat; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."LearningStat" ENABLE ROW LEVEL SECURITY;

--
-- Name: LessonItems; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."LessonItems" ENABLE ROW LEVEL SECURITY;

--
-- Name: LessonItems LessonItems_admin_write; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "LessonItems_admin_write" ON public."LessonItems" USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))) WITH CHECK ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: LessonItems LessonItems_read; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "LessonItems_read" ON public."LessonItems" FOR SELECT USING (((EXISTS ( SELECT 1
   FROM (public."Lessons" l
     JOIN public."Topics" t ON ((t."Id" = l."TopicId")))
  WHERE ((l."Id" = "LessonItems"."LessonId") AND (l."IsPublished" = true) AND (t."IsPublished" = true)))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: Lessons; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Lessons" ENABLE ROW LEVEL SECURITY;

--
-- Name: Lessons Lessons_admin_write; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Lessons_admin_write" ON public."Lessons" USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))) WITH CHECK ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: Lessons Lessons_read; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Lessons_read" ON public."Lessons" FOR SELECT USING (((("IsPublished" = true) AND (EXISTS ( SELECT 1
   FROM public."Topics" t
  WHERE ((t."Id" = "Lessons"."TopicId") AND (t."IsPublished" = true))))) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: MinigameSessions; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."MinigameSessions" ENABLE ROW LEVEL SECURITY;

--
-- Name: MinigameSessions MinigameSessions_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "MinigameSessions_owner" ON public."MinigameSessions" USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text))))) WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: Notification; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Notification" ENABLE ROW LEVEL SECURITY;

--
-- Name: OtpCodes; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."OtpCodes" ENABLE ROW LEVEL SECURITY;

--
-- Name: PostComments; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."PostComments" ENABLE ROW LEVEL SECURITY;

--
-- Name: Posts; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Posts" ENABLE ROW LEVEL SECURITY;

--
-- Name: QuizAttempts; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."QuizAttempts" ENABLE ROW LEVEL SECURITY;

--
-- Name: QuizModes; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."QuizModes" ENABLE ROW LEVEL SECURITY;

--
-- Name: QuizQuestions; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."QuizQuestions" ENABLE ROW LEVEL SECURITY;

--
-- Name: QuizSources; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."QuizSources" ENABLE ROW LEVEL SECURITY;

--
-- Name: Quizzes; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Quizzes" ENABLE ROW LEVEL SECURITY;

--
-- Name: Radical; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Radical" ENABLE ROW LEVEL SECURITY;

--
-- Name: Role; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Role" ENABLE ROW LEVEL SECURITY;

--
-- Name: SRSCards; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."SRSCards" ENABLE ROW LEVEL SECURITY;

--
-- Name: SRSReviewLogs; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."SRSReviewLogs" ENABLE ROW LEVEL SECURITY;

--
-- Name: SRSReviewLogs SRSReviewLogs_insert_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "SRSReviewLogs_insert_owner" ON public."SRSReviewLogs" FOR INSERT WITH CHECK (("CardId" IN ( SELECT "SRSCards"."Id"
   FROM public."SRSCards"
  WHERE ("SRSCards"."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))))));


--
-- Name: SrsCardLessons; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."SrsCardLessons" ENABLE ROW LEVEL SECURITY;

--
-- Name: SrsCardLessons SrsCardLessons_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "SrsCardLessons_owner" ON public."SrsCardLessons" USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text))))) WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: SystemExceptionLogs; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."SystemExceptionLogs" ENABLE ROW LEVEL SECURITY;

--
-- Name: Topics; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Topics" ENABLE ROW LEVEL SECURITY;

--
-- Name: Topics Topics_admin_write; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Topics_admin_write" ON public."Topics" USING ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))) WITH CHECK ((EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text)))));


--
-- Name: Topics Topics_read; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Topics_read" ON public."Topics" FOR SELECT USING ((("IsPublished" = true) OR (EXISTS ( SELECT 1
   FROM (public."User_Role" ur
     JOIN public."Role" r ON ((r."Id" = ur."RoleId")))
  WHERE ((ur."UserId" = ( SELECT "Users"."Id"
           FROM public."Users"
          WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))) AND ((r."RoleName")::text = 'ADMIN'::text))))));


--
-- Name: UserActivityLogs; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."UserActivityLogs" ENABLE ROW LEVEL SECURITY;

--
-- Name: UserLessonProgress; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."UserLessonProgress" ENABLE ROW LEVEL SECURITY;

--
-- Name: UserLessonProgress UserLessonProgress_owner; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "UserLessonProgress_owner" ON public."UserLessonProgress" USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text))))) WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = (auth.jwt() ->> 'email'::text)))));


--
-- Name: UserQuizStats; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."UserQuizStats" ENABLE ROW LEVEL SECURITY;

--
-- Name: User_Role; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."User_Role" ENABLE ROW LEVEL SECURITY;

--
-- Name: Users; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Users" ENABLE ROW LEVEL SECURITY;

--
-- Name: QuizSources Users can insert quiz sources for their quizzes; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY "Users can insert quiz sources for their quizzes" ON public."QuizSources" FOR INSERT WITH CHECK (("QuizId" IN ( SELECT q."Id"
   FROM (public."Quizzes" q
     JOIN public."Users" u ON ((u."Id" = q."CreatorId")))
  WHERE ((u."Email")::text = auth.email()))));


--
-- Name: Vocabularies; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."Vocabularies" ENABLE ROW LEVEL SECURITY;

--
-- Name: VocabularyBookmarks; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."VocabularyBookmarks" ENABLE ROW LEVEL SECURITY;

--
-- Name: VocabularyFolder; Type: ROW SECURITY; Schema: public; Owner: -
--

ALTER TABLE public."VocabularyFolder" ENABLE ROW LEVEL SECURITY;

--
-- Name: VocabularyBookmarks bookmarks_authenticated_all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY bookmarks_authenticated_all ON public."VocabularyBookmarks" TO authenticated USING (true) WITH CHECK (true);


--
-- Name: PostComments delete_postcomments; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY delete_postcomments ON public."PostComments" FOR DELETE USING (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = auth.email()))));


--
-- Name: VocabularyFolder folder_authenticated_all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY folder_authenticated_all ON public."VocabularyFolder" TO authenticated USING (true) WITH CHECK (true);


--
-- Name: PostComments insert_postcomments; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY insert_postcomments ON public."PostComments" FOR INSERT WITH CHECK (("UserId" = ( SELECT "Users"."Id"
   FROM public."Users"
  WHERE (("Users"."Email")::text = auth.email()))));


--
-- Name: KanjiComponents kanji_components_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY kanji_components_public_select ON public."KanjiComponents" FOR SELECT USING (true);


--
-- Name: Kanji kanji_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY kanji_public_select ON public."Kanji" FOR SELECT USING (true);


--
-- Name: Posts posts_authenticated_insert; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY posts_authenticated_insert ON public."Posts" FOR INSERT TO authenticated WITH CHECK (true);


--
-- Name: Posts posts_authenticated_update; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY posts_authenticated_update ON public."Posts" FOR UPDATE TO authenticated USING (true) WITH CHECK (true);


--
-- Name: Posts posts_insert; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY posts_insert ON public."Posts" FOR INSERT TO authenticated WITH CHECK (true);


--
-- Name: Posts posts_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY posts_public_select ON public."Posts" FOR SELECT USING (true);


--
-- Name: Posts posts_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY posts_select ON public."Posts" FOR SELECT USING (true);


--
-- Name: Posts posts_update; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY posts_update ON public."Posts" FOR UPDATE TO authenticated USING (true) WITH CHECK (true);


--
-- Name: QuizAttempts quizattempts_authenticated_all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY quizattempts_authenticated_all ON public."QuizAttempts" TO authenticated USING (true) WITH CHECK (true);


--
-- Name: QuizModes quizmodes_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY quizmodes_public_select ON public."QuizModes" FOR SELECT USING (true);


--
-- Name: Quizzes quizzes_authenticated_all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY quizzes_authenticated_all ON public."Quizzes" TO authenticated USING (true) WITH CHECK (true);


--
-- Name: Quizzes quizzes_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY quizzes_public_select ON public."Quizzes" FOR SELECT USING (true);


--
-- Name: Radical radical_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY radical_public_select ON public."Radical" FOR SELECT USING (true);


--
-- Name: Role role_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY role_public_select ON public."Role" FOR SELECT USING (true);


--
-- Name: PostComments select_postcomments; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY select_postcomments ON public."PostComments" FOR SELECT USING (true);


--
-- Name: SRSCards srs_cards_authenticated_all; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY srs_cards_authenticated_all ON public."SRSCards" TO authenticated USING (true) WITH CHECK (true);


--
-- Name: PostComments update_postcomments; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY update_postcomments ON public."PostComments" FOR UPDATE USING (true);


--
-- Name: User_Role user_role_authenticated_insert; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY user_role_authenticated_insert ON public."User_Role" FOR INSERT TO authenticated WITH CHECK (true);


--
-- Name: User_Role user_role_authenticated_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY user_role_authenticated_select ON public."User_Role" FOR SELECT TO authenticated USING (true);


--
-- Name: Users users_authenticated_insert; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY users_authenticated_insert ON public."Users" FOR INSERT TO authenticated WITH CHECK (true);


--
-- Name: Users users_authenticated_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY users_authenticated_select ON public."Users" FOR SELECT TO authenticated USING (true);


--
-- Name: Users users_authenticated_update; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY users_authenticated_update ON public."Users" FOR UPDATE TO authenticated USING (true) WITH CHECK (true);


--
-- Name: Vocabularies vocabularies_public_select; Type: POLICY; Schema: public; Owner: -
--

CREATE POLICY vocabularies_public_select ON public."Vocabularies" FOR SELECT USING (true);


--
-- PostgreSQL database dump complete
--

\unrestrict Xv4Vo4MN3vVg8B9IGCGXJbcu20XVmcFpBvmmpT0JA9YAwzqfhsFo6C8rApGgnzn

