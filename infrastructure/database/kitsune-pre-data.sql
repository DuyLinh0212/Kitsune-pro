--
-- PostgreSQL database dump
--


-- Dumped from database version 17.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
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

CREATE SCHEMA IF NOT EXISTS public;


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


