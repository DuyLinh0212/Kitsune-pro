import type { SrsTargetType, SrsRating, MinigameType, KnowledgeSkillCategory, KnowledgeNodeStatus } from '@/shared/config/enums';

export interface LearningTopicSummary {
  id: number;
  title: string;
  description: string | null;
  jlptLevel: number | null;
  isPublished: boolean;
  lessonCount: number;
  createdAt: string;
  imageUrl: string | null;
  completedLessonCount: number;
  progressPercentage: number;
}

export interface LearningLessonSummary {
  id: number;
  topicId: number;
  title: string;
  description: string | null;
  orderIndex: number;
  estimatedMinutes: number;
  isPublished: boolean;
  itemCount: number;
  completedItemCount: number;
  isCompleted: boolean;
  createdAt: string;
}

export interface LessonItemDetail {
  id: number;
  lessonId: number;
  itemType: SrsTargetType;
  vocabularyId: number | null;
  kanjiId: number | null;
  sourceFolderId: number | null;
  orderIndex: number;
  primaryText: string;
  readingText: string | null;
  meaningText: string;
  secondaryMeta: string | null;
  exampleSentence: string | null;
  exampleTranslation: string | null;
}

export interface LearningLessonDetail {
  id: number;
  topicId: number;
  title: string;
  description: string | null;
  orderIndex: number;
  estimatedMinutes: number;
  isPublished: boolean;
  completedItemCount: number;
  lastItemId: number | null;
  completedAt: string | null;
  items: LessonItemDetail[];
}

export interface UserLessonProgress {
  lessonId: number;
  completedItemCount: number;
  totalItemCount: number;
  lastItemId: number | null;
  lastStudiedAt: string;
  completedAt: string | null;
}

export interface SrsDueSummary {
  dueCount: number;
  totalLearnedCount: number;
  vocabularyDueCount: number;
  kanjiDueCount: number;
}

export interface SrsCardItem {
  cardId: number;
  targetType: SrsTargetType;
  vocabularyId: number | null;
  kanjiId: number | null;
  boxLevel: number;
  easeFactor: number;
  intervalDays: number;
  repetitions: number;
  nextReviewDate: string;
  lastReviewedAt: string | null;
  isDue: boolean;
  wrongCount: number;
  primaryText: string;
  readingText: string | null;
  meaningText: string;
  extraHint: string | null;
}

export interface SrsSession {
  scopeKind: string;
  scopeId: number | null;
  totalCards: number;
  dueCards: number;
  newCards: number;
  cards: SrsCardItem[];
}

export interface SrsReviewResult {
  cardId: number;
  previousBoxLevel: number;
  newBoxLevel: number;
  intervalDays: number;
  repetitions: number;
  rating: SrsRating;
  nextReviewDate: string;
  reviewedAt: string;
}

export interface SrsBoxBucket {
  boxLevel: number;
  cardCount: number;
}

export interface SrsDailyTrend {
  dateIso: string;
  totalReviews: number;
  correctReviews: number;
}

export interface SrsWeakCard {
  cardId: number;
  targetType: SrsTargetType;
  label: string;
  meaning: string;
  wrongCount: number;
  boxLevel: number;
}

export interface SrsStatsOverview {
  totalCards: number;
  dueCards: number;
  masteredCards: number;
  accuracyPercentage: number;
  boxDistribution: SrsBoxBucket[];
  mostMissedCards: SrsWeakCard[];
  fourteenDayTrend: SrsDailyTrend[];
}

export interface MinigameVocabularyItem {
  vocabularyId: number;
  word: string;
  pronunciation: string;
  meaning: string;
}

export interface MinigameSession {
  id: number;
  userId: number;
  gameType: MinigameType;
  score: number;
  correctCount: number;
  wrongCount: number;
  durationSeconds: number;
  createdAt: string;
}

export interface KnowledgeSkill {
  code: string;
  label: string;
  category: KnowledgeSkillCategory;
}

export interface KnowledgeGraphNode {
  skillCode: string;
  label: string;
  category: KnowledgeSkillCategory;
  attempts: number;
  correct: number;
  scorePercentage: number;
  status: KnowledgeNodeStatus;
  lastEvidenceAt: string | null;
}

export interface KnowledgeGraphProfile {
  totalAttempts: number;
  overallAccuracyPercentage: number;
  nodes: KnowledgeGraphNode[];
}

export interface DailyLearningActivity {
  dateIso: string;
  reviewsCount: number;
  quizAttemptsCount: number;
  examAttemptsCount: number;
}

export interface UserLearningStats {
  streakDays: number;
  totalXp: number;
  srsCardsDue: number;
  todayReviewedCount: number;
  totalQuizzesCompleted: number;
  totalExamsCompleted: number;
  weeklyActivity: DailyLearningActivity[];
}

export interface LeaderboardEntry {
  rank: number;
  userId: number;
  displayName: string;
  avatarUrl: string | null;
  quizCount: number;
  averageAccuracyPercentage: number;
  totalCorrectAnswers: number;
}
