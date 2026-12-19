import type { GlobalSearchEntityKind } from '@/shared/config/enums';

export interface GlobalSearchResultItem {
  entityKind: GlobalSearchEntityKind;
  entityId: string;
  title: string;
  subtitle: string;
  metadata: string | null;
}

export interface GlobalSearchResponse {
  keyword: string;
  posts: GlobalSearchResultItem[];
  quizzes: GlobalSearchResultItem[];
  vocabularies: GlobalSearchResultItem[];
  kanji: GlobalSearchResultItem[];
}
