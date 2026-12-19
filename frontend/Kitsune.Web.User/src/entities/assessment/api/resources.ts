import { requestApi, resource, type Page } from '@/shared/api';
import type { QuizMode, QuizSummary, QuizDetail, QuizAttempt, ExamSummary, ExamDetail, ExamAttemptSummary, ExamAttemptDetail, CreateExamQuestionInput, CreateQuizQuestionInput } from '../model/types';

export const assessmentRoot = '/api/assessment';
export const quizModes = resource<QuizMode[]>(assessmentRoot+'/quiz-modes');
export const quizzes = resource<Page<QuizSummary>>(assessmentRoot+'/quizzes');
export const exams = resource<Page<ExamSummary>>(assessmentRoot+'/exams');
export const getQuiz = (id:number) => resource<QuizDetail>(quizzes.path+'/'+id);
export const getExam = (id:number) => resource<ExamDetail>(exams.path+'/'+id);
export const getQuizHistory = (id:number) => resource<QuizAttempt[]>(getQuiz(id).path+'/attempts');
export const examHistory = resource<ExamAttemptSummary[]>(exams.path+'/attempts/me');
export const getExamResult = (id:number) => resource<ExamAttemptDetail>(exams.path+'/attempts/'+id);
export function setVisibility({path,isPublic}: {path:string;isPublic:boolean}) {
  return requestApi<void>(path+'/visibility',{method:'PATCH',body:{isPublic}});
}
export function removeAssessment(path:string) { return requestApi<void>(path,{method:'DELETE'}); }
export function restoreExam(id:number) { return requestApi<void>(getExam(id).path+'/restore',{method:'POST'}); }

export function createQuiz(body: Pick<QuizDetail,'title'|'description'|'timeLimitInSeconds'|'isPublic'|'quizModeId'> & {questions:CreateQuizQuestionInput[]}) {
  return requestApi<QuizDetail>(quizzes.path,{method:'POST',body});
}
export function createExam(body: Pick<ExamDetail,'title'|'description'|'timeLimitInSeconds'|'isPublic'|'jlptLevel'> & {questions:CreateExamQuestionInput[]}) {
  return requestApi<ExamDetail>(exams.path,{method:'POST',body});
}
export function submitQuiz({quizId,...body}: Pick<QuizAttempt,'quizId'|'correctAnswersCount'|'totalQuestionsCount'|'timeSpentInSeconds'>) {
  return requestApi<QuizAttempt>(getQuizHistory(quizId).path,{method:'POST',body});
}
export function submitExam({examId,...body}: {examId:number;timeSpentInSeconds:number;answers:{questionId:number;selectedAnswer:string|null}[]}) {
  return requestApi<ExamAttemptDetail>(getExam(examId).path+'/attempts',{method:'POST',body});
}
