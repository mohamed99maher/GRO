export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  userName: string;
  password: string;
}

export interface GoogleLoginRequest {
  idToken: string;
}

export interface AuthTokens {
  accessToken: string;
  refreshToken: string;
  expiresInMinutes?: number;
  tokenType?: string;
  firstName?: string;
  lastName?: string;

  profilePictureUrl?: string | null;
}

export interface AuthResult<T = unknown> {
  data?: T;
  success: boolean;
  message: string;
  errors: any;
}

export type LoginResponse = AuthResult<AuthTokens>;
export type RefreshResponse = AuthResult<AuthTokens>;

export interface VerifyEmailOtpRequest {
  email: string;
  code: string;
}

export interface ResetPasswordRequest {
  userId: string;
  token: string;
  newPassword: string;
}

export interface UserInfo {
  id: string;
  email: string;
  name: string;
}

export interface JwtPayload {
  role?: string;
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'?: string;
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'?: string;
  [key: string]: unknown;
}
export interface VerifyEmailOtpRequest {
  email: string;
  code: string;
}

export interface ResetPasswordRequest {
  userId: string;
  token: string;
  newPassword: string;
}


