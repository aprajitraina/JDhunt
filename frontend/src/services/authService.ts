import type { LoginResponse } from '../types';
import api, { clearToken, getToken, getUsername, isAuthenticated, setToken, setUsername } from './apiClient';

export async function login(username: string, password: string): Promise<LoginResponse> {
  const response = await api.post<LoginResponse>('/api/auth/login', { username, password });
  setToken(response.data.token);
  setUsername(response.data.username);
  return response.data;
}

export function logout(): void {
  clearToken();
}

export { clearToken, getToken, getUsername, isAuthenticated, setToken };
