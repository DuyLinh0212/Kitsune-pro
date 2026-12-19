export const route = {
  home: '/home', login: '/login', register: '/register', forgot: '/forgot-password',
  vocabulary: '/vocabulary', kanji: '/kanji', grammar: '/grammar', folders: '/folders',
  topics: '/topics', lessons: '/topics/lessons', review: '/srs', minigames: '/minigames',
  quizzes: '/quizzes', myQuizzes: '/my-quizzes', createQuiz: '/quiz-create',
  exams: '/exams', myExams: '/exams/mine', createExam: '/exams/create',
  posts: '/posts', messages: '/messages', leaderboard: '/leaderboard', profile: '/profile',
} as const;
export const pageSize = 12;
export const dailyTarget = 12;
export const searchDelay = 280;
export const notificationInterval = 60_000;
export const minPasswordLength = 6;
export const levels = [5,4,3,2,1] as const;
