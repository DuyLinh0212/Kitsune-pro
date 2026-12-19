import { fetchMobileJson } from '@/shared/api/httpClient';
import { JlptLevel, MOBILE_API_ENDPOINTS } from '@/shared/config/enums';

export interface MobilePagedResult<TItem> {
  items: TItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface MobileOverviewMetrics {
  totalVocabularies: number;
  totalKanji: number;
  totalGrammarPoints: number;
  totalTopics: number;
}

export interface MobileVocabularyItem {
  id: number;
  word: string;
  pronunciation: string | null;
  meaning: string;
}

export interface MobileKanjiItem {
  id: number;
  character: string;
  amHanViet: string;
  meaning: string;
  strokeCount: number;
  jlptLevel: number | null;
}

export interface MobileTopicItem {
  id: number;
  title: string;
  description: string | null;
  jlptLevel: number | null;
  lessonCount: number;
}

export interface MobilePostItem {
  id: number;
  title: string;
  excerpt: string;
  authorName: string;
  likesCount: number;
}

export function getMobileOverviewMetrics() {
  return fetchMobileJson<MobileOverviewMetrics>(MOBILE_API_ENDPOINTS.overview);
}

export function searchMobileVocabulariesByFilter(keyword: string) {
  return fetchMobileJson<MobilePagedResult<MobileVocabularyItem>>(MOBILE_API_ENDPOINTS.vocabularies, {
    keyword,
    page: 1,
    pageSize: 15,
  });
}

export function searchMobileKanjiByFilter(keyword: string, jlptLevel: JlptLevel) {
  return fetchMobileJson<MobilePagedResult<MobileKanjiItem>>(MOBILE_API_ENDPOINTS.kanji, {
    keyword,
    jlptLevel: jlptLevel === JlptLevel.All ? undefined : jlptLevel,
    page: 1,
    pageSize: 15,
  });
}

export function searchMobileTopicsByFilter(keyword: string, jlptLevel: JlptLevel) {
  return fetchMobileJson<MobilePagedResult<MobileTopicItem>>(MOBILE_API_ENDPOINTS.topics, {
    keyword,
    jlptLevel: jlptLevel === JlptLevel.All ? undefined : jlptLevel,
    publishFilter: 'Published',
    page: 1,
    pageSize: 15,
  });
}

export function searchMobilePostsByFilter(keyword: string) {
  return fetchMobileJson<MobilePagedResult<MobilePostItem>>(MOBILE_API_ENDPOINTS.posts, {
    keyword,
    page: 1,
    pageSize: 15,
  });
}
