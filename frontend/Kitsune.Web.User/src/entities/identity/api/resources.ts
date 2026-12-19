import { requestApi, resource, useResource } from '@/shared/api';
import type { AuthTokenResponse, UserProfile, UserProfileStats, PasswordResetDispatchResult } from '../model/types';

const auth = '/api/auth';
export const profile = resource<UserProfile>(auth+'/me');
export const profileStats = resource<UserProfileStats>(auth+'/profile/stats');
export function useCurrentUser() { return useResource(profile).data!; }

export function loginUser(body: {identifier: string; password: string}) {
  return requestApi<AuthTokenResponse>(auth+'/login', {method:'POST',body,anonymous:true});
}
export function registerUser(body: {username: string; fullName: string; email: string; password: string}) {
  return requestApi<AuthTokenResponse>(auth+'/register', {method:'POST',body,anonymous:true});
}
export function requestResetCode(email: string) {
  return requestApi<PasswordResetDispatchResult>(auth+'/forgot-password', {method:'POST',body:{email},anonymous:true});
}
export function resetPassword(body: {email:string; otpCode:string; newPassword:string}) {
  return requestApi<void>(auth+'/reset-password', {method:'POST',body,anonymous:true});
}
export function updateProfile(body: Pick<UserProfile,'username'|'fullName'|'avatarUrl'>) {
  return requestApi<UserProfile>(auth+'/profile', {method:'PATCH',body});
}
export function removeAvatar() { return requestApi<void>(auth+'/profile/avatar', {method:'DELETE'}); }
