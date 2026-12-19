export interface UserProfile {
  id: number;
  username: string;
  email: string;
  fullName: string | null;
  avatarUrl: string | null;
  isActive: boolean;
  isVerified: boolean;
  createdAt: string;
  roles: string[];
}

export interface UserProfileStats {
  vocabularyCardCount: number;
  kanjiCardCount: number;
  quizAttemptCount: number;
}

export interface AuthTokenResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: UserProfile;
}

export interface PasswordResetDispatchResult {
  message: string;
}
