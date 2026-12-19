import { clearSession, getAccessToken } from './session';

const base = (import.meta.env.VITE_API_BASE_URL ?? '').trim().replace(/\/+$/, '');
export type Params = Record<string, string | boolean | number | null | undefined>;
export interface Page<T> { items: T[]; totalCount: number; page: number; pageSize: number; totalPages: number }
export class ApiError extends Error {
  constructor(readonly status: number, readonly code = '') { super('Request failed'); }
}

export function buildApiUrl(path: string, params?: Params) {
  const query = new URLSearchParams();
  for (const [key, value] of Object.entries(params ?? {})) {
    if (value != null && String(value).trim()) query.set(key, String(value));
  }
  return base + path + (query.size ? '?' + query : '');
}

export async function requestApi<T>(
  path: string,
  options: { params?: Params; method?: 'GET' | 'POST' | 'PATCH' | 'DELETE' | 'PUT'; body?: unknown; signal?: AbortSignal; anonymous?: boolean } = {},
): Promise<T> {
  const token = options.anonymous ? undefined : getAccessToken();
  const headers = new Headers({Accept: 'application/json'});
  if (token) headers.set('Authorization', 'Bearer ' + token);
  if (options.body !== undefined) headers.set('Content-Type','application/json');
  const response = await fetch(buildApiUrl(path, options.params), {
    method: options.method, headers, signal: options.signal, body: JSON.stringify(options.body),
  });
  if (!response.ok) {
    if (response.status === 401 && token && token === getAccessToken()) clearSession();
    const problem = await response.json().catch(() => null);
    throw new ApiError(response.status, problem?.title);
  }
  if (response.status === 204 || response.headers.get('content-length') === '0') return undefined as T;
  return response.json() as Promise<T>;
}
