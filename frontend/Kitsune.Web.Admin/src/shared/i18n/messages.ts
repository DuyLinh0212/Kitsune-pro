import { SupportedLocale } from '../config/enums';

export interface AdminMessageDictionary {
  brandTitle: string;
  brandSubtitle: string;
  navDashboard: string;
  navUsers: string;
  navDictionary: string;
  navLearning: string;
  navAssessments: string;
  navCommunity: string;
  loadingDefault: string;
  emptyData: string;
  dbConnected: string;
  dbDisconnected: string;
  metricUsers: string;
  metricVocabularies: string;
  metricKanji: string;
  metricGrammar: string;
  metricTopics: string;
  metricLessons: string;
  metricExams: string;
  metricQuizzes: string;
  metricPosts: string;
  filterKeywordPlaceholder: string;
  filterAllLevels: string;
  filterStatusAll: string;
  filterStatusActive: string;
  filterStatusInactive: string;
  filterPublishAll: string;
  filterPublishPublished: string;
  filterPublishDraft: string;
  tabVocabulary: string;
  tabKanji: string;
  tabGrammar: string;
  colUser: string;
  colEmail: string;
  colRoles: string;
  colStatus: string;
  statusActive: string;
  statusInactive: string;
  statusPublished: string;
  statusDraft: string;
  paginationPrev: string;
  paginationNext: string;
  paginationStatus: string;
  lessonsUnit: string;
  questionsUnit: string;
  likesUnit: string;
  commentsUnit: string;
}

export const ADMIN_MESSAGES: Record<SupportedLocale, AdminMessageDictionary> = {
  [SupportedLocale.Vietnamese]: {
    brandTitle: 'KITSUNE',
    brandSubtitle: 'QUẢN TRỊ HỆ THỐNG',
    navDashboard: 'Tổng quan',
    navUsers: 'Người dùng',
    navDictionary: 'Kho từ điển',
    navLearning: 'Chủ đề học',
    navAssessments: 'Đề thi',
    navCommunity: 'Cộng đồng',
    loadingDefault: 'Đang tải...',
    emptyData: 'Chưa có dữ liệu',
    dbConnected: 'PostgreSQL hoạt động',
    dbDisconnected: 'Chưa kết nối dữ liệu',
    metricUsers: 'Người dùng',
    metricVocabularies: 'Từ vựng',
    metricKanji: 'Chữ Kanji',
    metricGrammar: 'Ngữ pháp',
    metricTopics: 'Chủ đề',
    metricLessons: 'Bài học',
    metricExams: 'Đề thi',
    metricQuizzes: 'Bộ Quiz',
    metricPosts: 'Bài viết',
    filterKeywordPlaceholder: 'Lọc theo từ khóa...',
    filterAllLevels: 'Tất cả JLPT',
    filterStatusAll: 'Tất cả trạng thái',
    filterStatusActive: 'Đang hoạt động',
    filterStatusInactive: 'Tạm khóa',
    filterPublishAll: 'Tất cả xuất bản',
    filterPublishPublished: 'Đã xuất bản',
    filterPublishDraft: 'Bản nháp',
    tabVocabulary: 'Từ vựng',
    tabKanji: 'Kanji',
    tabGrammar: 'Ngữ pháp',
    colUser: 'Tài khoản',
    colEmail: 'Email',
    colRoles: 'Vai trò',
    colStatus: 'Trạng thái',
    statusActive: 'Hoạt động',
    statusInactive: 'Tạm khóa',
    statusPublished: 'Xuất bản',
    statusDraft: 'Nháp',
    paginationPrev: 'Trước',
    paginationNext: 'Sau',
    paginationStatus: 'Trang',
    lessonsUnit: 'bài học',
    questionsUnit: 'câu hỏi',
    likesUnit: 'thích',
    commentsUnit: 'bình luận',
  },
  [SupportedLocale.English]: {
    brandTitle: 'KITSUNE',
    brandSubtitle: 'ADMIN CONSOLE',
    navDashboard: 'Dashboard',
    navUsers: 'Users',
    navDictionary: 'Dictionary',
    navLearning: 'Topics',
    navAssessments: 'Exams',
    navCommunity: 'Community',
    loadingDefault: 'Loading...',
    emptyData: 'No data available',
    dbConnected: 'PostgreSQL online',
    dbDisconnected: 'Database offline',
    metricUsers: 'Users',
    metricVocabularies: 'Vocabularies',
    metricKanji: 'Kanji',
    metricGrammar: 'Grammar',
    metricTopics: 'Topics',
    metricLessons: 'Lessons',
    metricExams: 'Exams',
    metricQuizzes: 'Quizzes',
    metricPosts: 'Posts',
    filterKeywordPlaceholder: 'Filter by keyword...',
    filterAllLevels: 'All JLPT',
    filterStatusAll: 'All statuses',
    filterStatusActive: 'Active',
    filterStatusInactive: 'Inactive',
    filterPublishAll: 'All visibility',
    filterPublishPublished: 'Published',
    filterPublishDraft: 'Draft',
    tabVocabulary: 'Vocabulary',
    tabKanji: 'Kanji',
    tabGrammar: 'Grammar',
    colUser: 'Account',
    colEmail: 'Email',
    colRoles: 'Roles',
    colStatus: 'Status',
    statusActive: 'Active',
    statusInactive: 'Inactive',
    statusPublished: 'Published',
    statusDraft: 'Draft',
    paginationPrev: 'Previous',
    paginationNext: 'Next',
    paginationStatus: 'Page',
    lessonsUnit: 'lessons',
    questionsUnit: 'questions',
    likesUnit: 'likes',
    commentsUnit: 'comments',
  },
  [SupportedLocale.Japanese]: {
    brandTitle: 'KITSUNE',
    brandSubtitle: '管理コンソール',
    navDashboard: 'ダッシュボード',
    navUsers: 'ユーザー',
    navDictionary: '辞書データ',
    navLearning: 'トピック',
    navAssessments: '試験管理',
    navCommunity: 'コミュニティ',
    loadingDefault: '読み込み中...',
    emptyData: 'データがありません',
    dbConnected: 'PostgreSQL接続中',
    dbDisconnected: '未接続',
    metricUsers: 'ユーザー',
    metricVocabularies: '語彙',
    metricKanji: '漢字',
    metricGrammar: '文法',
    metricTopics: 'トピック',
    metricLessons: 'レッスン',
    metricExams: '試験',
    metricQuizzes: 'クイズ',
    metricPosts: '投稿',
    filterKeywordPlaceholder: 'キーワードで絞り込み...',
    filterAllLevels: '全JLPT',
    filterStatusAll: 'すべての状態',
    filterStatusActive: '有効',
    filterStatusInactive: '無効',
    filterPublishAll: 'すべて',
    filterPublishPublished: '公開済み',
    filterPublishDraft: '下書き',
    tabVocabulary: '語彙',
    tabKanji: '漢字',
    tabGrammar: '文法',
    colUser: 'アカウント',
    colEmail: 'メール',
    colRoles: 'ロール',
    colStatus: '状態',
    statusActive: '有効',
    statusInactive: '無効',
    statusPublished: '公開',
    statusDraft: '下書き',
    paginationPrev: '前へ',
    paginationNext: '次へ',
    paginationStatus: 'ページ',
    lessonsUnit: 'レッスン',
    questionsUnit: '問',
    likesUnit: 'いいね',
    commentsUnit: 'コメント',
  },
};
