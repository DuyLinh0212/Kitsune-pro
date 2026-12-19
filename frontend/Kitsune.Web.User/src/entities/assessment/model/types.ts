import type { ExamQuestionType } from '@/shared/config/enums';

export interface QuizMode {
  id: number;
  modeCode: string;
  modeName: string;
  description: string | null;
  isActive: boolean;
}

export interface QuizSummary {
  id: number;
  title: string;
  description: string | null;
  modeName: string;
  timeLimitInSeconds: number;
  isPublic: boolean;
  createdAt: string;
  creatorId: number;
  creatorName: string | null;
  quizModeId: number;
  attemptCount: number;
}

export interface QuizQuestion {
  questionId: number;
  vocabularyId: number | null;
  kanjiId: number | null;
  prompt: string;
  subPrompt: string | null;
  options: string[];
  correctAnswer: string;
}

export interface QuizDetail {
  id: number;
  creatorId: number;
  creatorName: string | null;
  quizModeId: number;
  modeName: string;
  title: string;
  description: string | null;
  timeLimitInSeconds: number;
  isPublic: boolean;
  createdAt: string;
  questions: QuizQuestion[];
}

export interface QuizAttempt {
  id: number;
  quizId: number;
  userId: number;
  userName: string | null;
  correctAnswersCount: number;
  totalQuestionsCount: number;
  accuracyPercentage: number;
  timeSpentInSeconds: number;
  createdAt: string;
}

export interface ExamSummary {
  id: number;
  title: string;
  description: string | null;
  jlptLevel: number | null;
  timeLimitInSeconds: number | null;
  isPublic: boolean;
  questionCount: number;
  createdAt: string;
  creatorId: number;
  creatorName: string | null;
  attemptCount: number;
  isDeleted: boolean;
}

export interface ExamQuestion {
  id: number;
  examId: number;
  questionType: ExamQuestionType;
  questionText: string | null;
  passageText: string | null;
  options: string[];
  correctAnswer: string | null;
  explanation: string | null;
  orderIndex: number;
}

export interface ExamDetail {
  id: number;
  creatorId: number;
  creatorName: string | null;
  title: string;
  description: string | null;
  jlptLevel: number | null;
  timeLimitInSeconds: number | null;
  isPublic: boolean;
  isDeleted: boolean;
  createdAt: string;
  questions: ExamQuestion[];
}

export interface ExamAttemptAnswer {
  questionId: number;
  selectedAnswer: string | null;
  correctAnswer: string | null;
  isCorrect: boolean;
  explanation: string | null;
}

export interface ExamAttemptSummary {
  id: number;
  examId: number;
  examTitle: string | null;
  userId: number;
  accuracyPercentage: number;
  timeSpentInSeconds: number;
  correctAnswersCount: number;
  totalQuestionsCount: number;
  createdAt: string;
}

export interface ExamAttemptDetail {
  id: number;
  examId: number;
  examTitle: string | null;
  userId: number;
  accuracyPercentage: number;
  timeSpentInSeconds: number;
  correctAnswersCount: number;
  totalQuestionsCount: number;
  createdAt: string;
  answers: ExamAttemptAnswer[];
}

export interface CreateExamQuestionInput {
  questionType: ExamQuestionType;
  questionText: string | null;
  passageText: string | null;
  options: string[];
  correctAnswer: string;
  explanation: string | null;
  orderIndex: number;
}

export interface CreateQuizQuestionInput {
  vocabularyId: number | null;
  questionText: string;
  options: string[];
  correctAnswer: string;
}
