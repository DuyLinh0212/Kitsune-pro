import { fetchAdminJson } from '@/shared/api/httpClient';
import {
  ADMIN_API_ENDPOINTS,
  AccountStatusFilter,
  DatabaseHealthState,
  JlptLevel,
  TopicPublishFilter,
} from '@/shared/config/enums';

export interface PagedResult<TItem> {
  items: TItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface DatabaseHealthSnapshot {
  state: DatabaseHealthState;
  databaseName: string;
  serverVersion: string;
  latencyMilliseconds: number;
}

export interface SystemOverviewMetrics {
  totalVocabularies: number;
  totalKanji: number;
  totalGrammarPoints: number;
  totalTopics: number;
  totalLessons: number;
  totalExams: number;
  totalQuizzes: number;
  totalPosts: number;
  totalUsers: number;
}

export interface AdminUserSummary {
  id: number;
  username: string;
  email: string;
  fullName: string | null;
  isActive: boolean;
  isVerified: boolean;
  roles: string[];
}

export interface VocabularySummary {
  id: number;
  word: string;
  pronunciation: string | null;
  meaning: string;
  languageCode: string | null;
}

export interface KanjiSummary {
  id: number;
  character: string;
  amHanViet: string;
  meaning: string;
  strokeCount: number;
  jlptLevel: number | null;
}

export interface GrammarPointSummary {
  id: number;
  title: string;
  meaning: string;
  structure: string | null;
  jlptLevel: number | null;
}

export interface LearningTopicSummary {
  id: number;
  title: string;
  description: string | null;
  jlptLevel: number | null;
  isPublished: boolean;
  lessonCount: number;
}

export interface ExamSummary {
  id: number;
  title: string;
  description: string | null;
  jlptLevel: number | null;
  questionCount: number;
  isPublic: boolean;
}

export interface CommunityPostSummary {
  id: number;
  title: string;
  excerpt: string;
  authorName: string;
  likesCount: number;
  commentsCount: number;
}

export function getAdminSystemHealth(signal?: AbortSignal) {
  return fetchAdminJson<DatabaseHealthSnapshot>(ADMIN_API_ENDPOINTS.systemHealth, undefined, signal);
}

export function getAdminOverviewMetrics(signal?: AbortSignal) {
  return fetchAdminJson<SystemOverviewMetrics>(ADMIN_API_ENDPOINTS.systemOverview, undefined, signal);
}

export function searchUsersByFilter(
  keyword: string,
  status: AccountStatusFilter,
  page: number,
  signal?: AbortSignal,
) {
  return fetchAdminJson<PagedResult<AdminUserSummary>>(
    ADMIN_API_ENDPOINTS.users,
    { keyword, status, page, pageSize: 12 },
    signal,
  );
}

export function searchAdminVocabulariesByFilter(keyword: string, page: number, signal?: AbortSignal) {
  return fetchAdminJson<PagedResult<VocabularySummary>>(
    ADMIN_API_ENDPOINTS.vocabularies,
    { keyword, page, pageSize: 12 },
    signal,
  );
}

export function searchAdminKanjiByFilter(keyword: string, jlptLevel: JlptLevel, page: number, signal?: AbortSignal) {
  return fetchAdminJson<PagedResult<KanjiSummary>>(
    ADMIN_API_ENDPOINTS.kanji,
    { keyword, jlptLevel: jlptLevel === JlptLevel.All ? undefined : jlptLevel, page, pageSize: 12 },
    signal,
  );
}

export function searchAdminGrammarByFilter(keyword: string, jlptLevel: JlptLevel, page: number, signal?: AbortSignal) {
  return fetchAdminJson<PagedResult<GrammarPointSummary>>(
    ADMIN_API_ENDPOINTS.grammar,
    { keyword, jlptLevel: jlptLevel === JlptLevel.All ? undefined : jlptLevel, page, pageSize: 12 },
    signal,
  );
}

export function searchAdminTopicsByFilter(
  keyword: string,
  jlptLevel: JlptLevel,
  publishFilter: TopicPublishFilter,
  page: number,
  signal?: AbortSignal,
) {
  return fetchAdminJson<PagedResult<LearningTopicSummary>>(
    ADMIN_API_ENDPOINTS.topics,
    { keyword, jlptLevel: jlptLevel === JlptLevel.All ? undefined : jlptLevel, publishFilter, page, pageSize: 12 },
    signal,
  );
}

export function searchAdminExamsByFilter(keyword: string, jlptLevel: JlptLevel, page: number, signal?: AbortSignal) {
  return fetchAdminJson<PagedResult<ExamSummary>>(
    ADMIN_API_ENDPOINTS.exams,
    { keyword, jlptLevel: jlptLevel === JlptLevel.All ? undefined : jlptLevel, page, pageSize: 12 },
    signal,
  );
}

export function searchAdminPostsByFilter(keyword: string, page: number, signal?: AbortSignal) {
  return fetchAdminJson<PagedResult<CommunityPostSummary>>(
    ADMIN_API_ENDPOINTS.posts,
    { keyword, page, pageSize: 12 },
    signal,
  );
}
