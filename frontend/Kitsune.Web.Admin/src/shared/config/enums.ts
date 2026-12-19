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

export enum AccountStatusFilter {
  All = 'All',
  Active = 'Active',
  Inactive = 'Inactive',
}

export enum TopicPublishFilter {
  All = 'All',
  Published = 'Published',
  Draft = 'Draft',
}

export enum DictionaryCategory {
  Vocabulary = 'vocabulary',
  Kanji = 'kanji',
  Grammar = 'grammar',
}

export enum DatabaseHealthState {
  Healthy = 'Healthy',
  Degraded = 'Degraded',
  Unconfigured = 'Unconfigured',
}

export enum AdminRoutePath {
  Dashboard = '/',
  Users = '/users',
  Dictionary = '/dictionary',
  Learning = '/learning',
  Assessments = '/assessments',
  Community = '/community',
}

export const ADMIN_API_ENDPOINTS = {
  systemHealth: '/api/system/health',
  systemOverview: '/api/system/overview',
  users: '/api/identity/users',
  roles: '/api/identity/roles',
  vocabularies: '/api/dictionary/vocabularies',
  kanji: '/api/dictionary/kanji',
  grammar: '/api/dictionary/grammar',
  topics: '/api/learning/topics',
  exams: '/api/assessment/exams',
  posts: '/api/community/posts',
} as const;
