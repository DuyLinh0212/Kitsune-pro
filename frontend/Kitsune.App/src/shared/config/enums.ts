export enum SupportedLocale {
  Vietnamese = 'vi',
  English = 'en',
  Japanese = 'ja',
}

export enum JlptLevel {
  All = 0,
  N1 = 1,
  N2 = 2,
  N3 = 3,
  N4 = 4,
  N5 = 5,
}

export enum MobileTabRoute {
  Home = 'home',
  Dictionary = 'dictionary',
  Learning = 'learning',
  Community = 'community',
}

export enum DictionaryCategory {
  Vocabulary = 'vocabulary',
  Kanji = 'kanji',
}

export const MOBILE_API_ENDPOINTS = {
  overview: '/api/system/overview',
  vocabularies: '/api/dictionary/vocabularies',
  kanji: '/api/dictionary/kanji',
  topics: '/api/learning/topics',
  posts: '/api/community/posts',
} as const;
