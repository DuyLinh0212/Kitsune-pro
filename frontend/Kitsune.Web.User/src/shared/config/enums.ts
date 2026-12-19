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

export enum DictionaryCategory {
  Vocabulary = 'vocabulary',
  Kanji = 'kanji',
  Grammar = 'grammar',
}

export enum SrsTargetType {
  Vocabulary = 'Vocabulary',
  Kanji = 'Kanji',
}

export enum SrsRating {
  Again = 'Again',
  Hard = 'Hard',
  Good = 'Good',
  Easy = 'Easy',
}

export enum MinigameType {
  BubblePop = 'BubblePop',
  KanaPath = 'KanaPath',
  MemoryMatch = 'MemoryMatch',
  Listening = 'Listening',
}

export enum ExamQuestionType {
  KanjiReading = 'KanjiReading',
  KanjiWriting = 'KanjiWriting',
  ContextMeaning = 'ContextMeaning',
  Synonym = 'Synonym',
  WordUsage = 'WordUsage',
  GrammarFill = 'GrammarFill',
  SentenceOrder = 'SentenceOrder',
  TextGrammar = 'TextGrammar',
  ReadingShort = 'ReadingShort',
  ReadingMedium = 'ReadingMedium',
  ReadingLong = 'ReadingLong',
  ReadingCompare = 'ReadingCompare',
  ReadingInfo = 'ReadingInfo',
  Listening = 'Listening',
  General = 'General',
}

export enum KnowledgeSkillCategory {
  Vocabulary = 'Vocabulary',
  Kanji = 'Kanji',
  Grammar = 'Grammar',
  Reading = 'Reading',
}

export enum KnowledgeNodeStatus {
  Learning = 'Learning',
  Weak = 'Weak',
  Growing = 'Growing',
  Strong = 'Strong',
}

export enum NotificationType {
  System = 'System',
  PostComment = 'PostComment',
  CommentReply = 'CommentReply',
  QuizAttempt = 'QuizAttempt',
}

export enum FolderItemCopyKind {
  Vocabulary = 'Vocabulary',
  Kanji = 'Kanji',
}

export enum GlobalSearchEntityKind {
  Post = 'Post',
  Quiz = 'Quiz',
  Vocabulary = 'Vocabulary',
  Kanji = 'Kanji',
}

export enum AssessmentVisibilityFilter {
  All = 'All',
  PublicOnly = 'PublicOnly',
  PrivateOnly = 'PrivateOnly',
}

export enum TopicPublishFilter {
  All = 'All',
  Published = 'Published',
  Draft = 'Draft',
}

export enum PostSortOrder {
  Newest = 'Newest',
  MostLiked = 'MostLiked',
}

export enum LearningEvidenceSourceType {
  Srs = 'Srs',
  Exam = 'Exam',
  Legacy = 'Legacy',
}
