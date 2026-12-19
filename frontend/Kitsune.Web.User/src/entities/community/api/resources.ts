import { requestApi, resource, type Page } from '@/shared/api';
import type { CommunityPostSummary,CommunityPostDetail,PostCommentNode,ItemComment,NotificationFeed } from '../model/types';
export const communityRoot = '/api/community';
export const posts = resource<Page<CommunityPostSummary>>(communityRoot+'/posts');
export const notifications = resource<NotificationFeed>(communityRoot+'/notifications');
export const itemComments = resource<ItemComment[]>(communityRoot+'/item-comments');
export const getPost = (id:number) => resource<CommunityPostDetail>(posts.path+'/'+id);
export const getComments = (id:number) => resource<PostCommentNode[]>(getPost(id).path+'/comments');
const commentPath = (id:number) => communityRoot+'/comments/'+id;

export function markRead(id?:number) {
  return requestApi<void | number>(notifications.path+(id?'/'+id+'/read':'/read-all'), {method:'PATCH'});
}
export function createPost(body: Pick<CommunityPostDetail,'title'|'content'|'quizId'|'imageUrl'>) {
  return requestApi<CommunityPostDetail>(posts.path,{method:'POST',body});
}
export function addPostComment({postId,...body}: Pick<PostCommentNode,'postId'|'content'|'parentCommentId'|'imageUrl'>) {
  return requestApi<PostCommentNode>(getComments(postId).path,{method:'POST',body});
}
export function addItemComment(body: Pick<ItemComment,'content'|'kanjiId'|'vocabularyId'>) {
  return requestApi<ItemComment>(itemComments.path,{method:'POST',body});
}
export function likePost(id:number) { return requestApi<void>(getPost(id).path+'/like',{method:'POST'}); }
export function likeComment(id:number) { return requestApi<void>(commentPath(id)+'/like',{method:'POST'}); }
export function deletePost(id:number) { return requestApi<void>(getPost(id).path,{method:'DELETE'}); }
export function deleteComment(id:number) { return requestApi<void>(commentPath(id),{method:'DELETE'}); }
export function deleteItemComment(id:number) { return requestApi<void>(itemComments.path+'/'+id,{method:'DELETE'}); }
