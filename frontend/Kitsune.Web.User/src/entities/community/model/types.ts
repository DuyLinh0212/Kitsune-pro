import type { NotificationType } from '@/shared/config/enums';

export interface CommunityPostSummary {
  id: number;
  title: string;
  excerpt: string;
  authorName: string;
  likesCount: number;
  commentsCount: number;
  createdAt: string;
  userId: number;
  authorAvatarUrl: string | null;
  quizId: number | null;
  quizTitle: string | null;
  imageUrl: string | null;
}

export interface CommunityPostDetail {
  id: number;
  userId: number;
  title: string;
  content: string;
  authorName: string;
  authorAvatarUrl: string | null;
  likesCount: number;
  commentsCount: number;
  quizId: number | null;
  quizTitle: string | null;
  imageUrl: string | null;
  createdAt: string;
}

export interface PostCommentNode {
  id: number;
  postId: number;
  userId: number;
  authorName: string;
  authorAvatarUrl: string | null;
  content: string;
  parentCommentId: number | null;
  likesCount: number;
  imageUrl: string | null;
  createdAt: string;
  replies: PostCommentNode[];
}

export interface ItemComment {
  id: number;
  userId: number;
  postId: number;
  vocabularyId: number | null;
  kanjiId: number | null;
  content: string;
  authorName: string;
  authorAvatarUrl: string | null;
  isOwn: boolean;
  createdAt: string;
}

export interface Notification {
  id: number;
  userId: number;
  type: NotificationType;
  title: string;
  message: string;
  isRead: boolean;
  relatedPostId: string | null;
  relatedCommentId: number | null;
  relatedUserId: number | null;
  createdAt: string;
}

export interface NotificationFeed {
  unreadCount: number;
  items: Notification[];
}
