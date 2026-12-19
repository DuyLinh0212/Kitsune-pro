import { requestApi, resource, type Page } from '@/shared/api';
import type { MinigameType } from '@/shared/config';
import type { LearningTopicSummary, LearningLessonSummary, LearningLessonDetail, UserLessonProgress, SrsDueSummary, SrsSession, SrsStatsOverview, SrsReviewResult, UserLearningStats, MinigameVocabularyItem, MinigameSession, KnowledgeGraphProfile, LeaderboardEntry } from '../model/types';

export const learningRoot = '/api/learning';
export const topics = resource<Page<LearningTopicSummary>>(learningRoot+'/topics');
export const getLessons = (id:number) => resource<LearningLessonSummary[]>(topics.path+'/'+id+'/lessons');
export const getLesson = (id:number) => resource<LearningLessonDetail>(learningRoot+'/lessons/'+id);
export const learningStats = resource<UserLearningStats>(learningRoot+'/stats/me');
export const leaderboard = resource<LeaderboardEntry[]>(learningRoot+'/leaderboard');
export const knowledge = resource<KnowledgeGraphProfile>(learningRoot+'/knowledge/profile');
export const getExamKnowledge = (id:number) => resource<KnowledgeGraphProfile>(learningRoot+'/knowledge/exams/'+id);
export const gameWords = resource<MinigameVocabularyItem[]>(learningRoot+'/minigames/vocabulary');
export const srsRoot = learningRoot+'/srs';
export const dueSummary = resource<SrsDueSummary>(srsRoot+'/due-summary');
export const srsOverview = resource<SrsStatsOverview>(srsRoot+'/overview');
export function getReviewSession(folder?:number, lesson?:number) {
  const scope = folder ? 'folder/'+folder : lesson ? 'lesson/'+lesson : 'global';
  return resource<SrsSession>(srsRoot+'/sessions/'+scope);
}
export function recordLessonProgress({lessonId,...body}: Pick<UserLessonProgress,'lessonId'|'completedItemCount'|'lastItemId'>) {
  return requestApi<UserLessonProgress>(getLesson(lessonId).path+'/progress',{method:'PUT',body});
}
export function reviewCard({cardId, isCorrect}: {cardId:number;isCorrect?:boolean}) {
  const path = srsRoot+'/cards/'+cardId;
  return isCorrect === undefined
    ? requestApi<SrsReviewResult>(path+'/flashcard-complete',{method:'POST'})
    : requestApi<SrsReviewResult>(path+'/review',{method:'POST',body:{isCorrect}});
}
export function recordGame(body: {gameType:MinigameType;score:number;correctCount:number;wrongCount:number;durationSeconds:number}) {
  return requestApi<MinigameSession>(learningRoot+'/minigames/sessions',{method:'POST',body});
}
