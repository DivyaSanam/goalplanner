const API_BASE = 'http://localhost:5197/api';
const TOKEN_KEY = 'token';

function getToken(): string {
  const token = localStorage.getItem(TOKEN_KEY);
  if (!token) {
    throw new Error('Authentication required');
  }
  return token;
}

function clearAuthAndRedirect(): void {
  localStorage.removeItem(TOKEN_KEY);
  window.location.href = '/login';
}

interface AuthFetchOptions extends RequestInit {
  skipAuth?: boolean;
}

export async function authFetch(
  path: string,
  options: AuthFetchOptions = {}
): Promise<Response> {
  const { skipAuth = false, headers = {}, ...rest } = options;

  const allHeaders: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(headers as Record<string, string>),
  };

  if (!skipAuth) {
    try {
      allHeaders['Authorization'] = `Bearer ${getToken()}`;
    } catch {
      clearAuthAndRedirect();
      throw new Error('Authentication required');
    }
  }

  const url = path.startsWith('http') ? path : `${API_BASE}${path.startsWith('/') ? '' : '/'}${path}`;
  const res = await fetch(url, { ...rest, headers: allHeaders });

  if (res.status === 401) {
    console.error('[API] 401 Unauthorized:', path, res.status, await res.text());
    clearAuthAndRedirect();
    throw new Error('Session expired. Please log in again.');
  }

  if (!res.ok) {
    const text = await res.text();
    console.error('[API] Request failed:', path, res.status, text);
  }

  return res;
}

// Goal API
export interface Goal {
  id: string;
  title: string;
  targetDate: string;
  progressPercentage: number;
  isArchived: boolean;
}

export async function fetchGoals(): Promise<Goal[]> {
  const res = await authFetch('/goals');
  if (!res.ok) throw new Error('Failed to fetch goals');
  return res.json();
}

export async function createGoal(payload: {
  title: string;
  targetDate: string;
  progressPercentage: number;
  isArchived?: boolean;
}): Promise<Goal> {
  const res = await authFetch('/goals', {
    method: 'POST',
    body: JSON.stringify(payload),
  });
  if (!res.ok) {
    const msg = await res.text();
    throw new Error(msg || 'Failed to create goal');
  }
  return res.json();
}

export async function updateGoal(
  id: string,
  payload: {
    title?: string;
    targetDate?: string;
    progressPercentage?: number;
    isArchived?: boolean;
  }
): Promise<Goal> {
  const res = await authFetch(`/goals/${id}`, {
    method: 'PUT',
    body: JSON.stringify(payload),
  });
  if (!res.ok) {
    const msg = await res.text();
    throw new Error(msg || 'Failed to update goal');
  }
  return res.json();
}

export async function deleteGoal(id: string): Promise<void> {
  const res = await authFetch(`/goals/${id}`, { method: 'DELETE' });
  if (!res.ok) throw new Error('Failed to delete goal');
}

// Auth API (no token required)
export interface AuthResponse {
  token: string;
  userId: string;
  username: string;
}

export async function login(username: string, password: string): Promise<AuthResponse> {
  const res = await authFetch('/auth/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
    skipAuth: true,
  });
  if (!res.ok) {
    const text = await res.text();
    console.error('[API] Login failed:', res.status, text);
    throw new Error('Invalid username or password');
  }
  return res.json();
}

export async function register(username: string, password: string): Promise<AuthResponse> {
  const res = await authFetch('/auth/register', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
    skipAuth: true,
  });
  if (!res.ok) {
    const text = await res.text();
    console.error('[API] Register failed:', res.status, text);
    throw new Error(text || 'Registration failed');
  }
  return res.json();
}

export function getStoredToken(): string | null {
  return localStorage.getItem(TOKEN_KEY);
}

export function setStoredToken(token: string): void {
  localStorage.setItem(TOKEN_KEY, token);
}

export function clearStoredToken(): void {
  localStorage.removeItem(TOKEN_KEY);
}
