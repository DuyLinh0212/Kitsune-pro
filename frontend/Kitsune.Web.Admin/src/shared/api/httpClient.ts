const configuredBaseUrl = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.trim() ?? '';

export function buildAdminApiUrl(
  path: string,
  params?: Record<string, string | number | undefined | null>,
): string {
  const base = configuredBaseUrl.replace(/\/+$/, '');
  const search = new URLSearchParams();

  if (params) {
    for (const [key, value] of Object.entries(params)) {
      if (value !== undefined && value !== null && String(value).trim() !== '') {
        search.set(key, String(value));
      }
    }
  }

  const queryString = search.toString();
  const fullPath = queryString ? `${path}?${queryString}` : path;
  return base ? `${base}${fullPath}` : fullPath;
}

export async function fetchAdminJson<TResponse>(
  path: string,
  params?: Record<string, string | number | undefined | null>,
  signal?: AbortSignal,
): Promise<TResponse> {
  const response = await fetch(buildAdminApiUrl(path, params), {
    method: 'GET',
    headers: { Accept: 'application/json' },
    signal,
  });

  if (!response.ok) {
    throw new Error(`HTTP_${response.status}`);
  }

  return (await response.json()) as TResponse;
}
