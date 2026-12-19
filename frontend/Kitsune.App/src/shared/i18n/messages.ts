import { SupportedLocale } from '../config/enums';

export interface MobileMessages {
  brandTitle: string;
  tabOverview: string;
  tabDictionary: string;
  tabLearning: string;
  tabCommunity: string;
  loadingDefault: string;
  emptyData: string;
  searchPlaceholder: string;
  filterAllLevels: string;
  vocabTab: string;
  kanjiTab: string;
  metricVocab: string;
  metricKanji: string;
  metricGrammar: string;
  metricTopics: string;
  lessonsUnit: string;
  strokesUnit: string;
  likesUnit: string;
}

export const MOBILE_MESSAGES: Record<SupportedLocale, MobileMessages> = {
  [SupportedLocale.Vietnamese]: {
    brandTitle: 'KITSUNE',
    tabOverview: 'Tổng quan',
    tabDictionary: 'Tra cứu',
    tabLearning: 'Học tập',
    tabCommunity: 'Cộng đồng',
    loadingDefault: 'Đang tải...',
    emptyData: 'Chưa có dữ liệu',
    searchPlaceholder: 'Nhập từ khóa lọc...',
    filterAllLevels: 'Tất cả',
    vocabTab: 'Từ vựng',
    kanjiTab: 'Kanji',
    metricVocab: 'Từ vựng',
    metricKanji: 'Kanji',
    metricGrammar: 'Ngữ pháp',
    metricTopics: 'Chủ đề',
    lessonsUnit: 'bài học',
    strokesUnit: 'nét',
    likesUnit: 'thích',
  },
  [SupportedLocale.English]: {
    brandTitle: 'KITSUNE',
    tabOverview: 'Overview',
    tabDictionary: 'Dictionary',
    tabLearning: 'Learning',
    tabCommunity: 'Community',
    loadingDefault: 'Loading...',
    emptyData: 'No data available',
    searchPlaceholder: 'Filter by keyword...',
    filterAllLevels: 'All',
    vocabTab: 'Vocabulary',
    kanjiTab: 'Kanji',
    metricVocab: 'Vocabularies',
    metricKanji: 'Kanji',
    metricGrammar: 'Grammar',
    metricTopics: 'Topics',
    lessonsUnit: 'lessons',
    strokesUnit: 'strokes',
    likesUnit: 'likes',
  },
  [SupportedLocale.Japanese]: {
    brandTitle: 'KITSUNE',
    tabOverview: '概要',
    tabDictionary: '辞書',
    tabLearning: '学習',
    tabCommunity: '交流',
    loadingDefault: '読み込み中...',
    emptyData: 'データがありません',
    searchPlaceholder: 'キーワードで絞り込み...',
    filterAllLevels: 'すべて',
    vocabTab: '語彙',
    kanjiTab: '漢字',
    metricVocab: '語彙',
    metricKanji: '漢字',
    metricGrammar: '文法',
    metricTopics: 'トピック',
    lessonsUnit: 'レッスン',
    strokesUnit: '画',
    likesUnit: 'いいね',
  },
};
