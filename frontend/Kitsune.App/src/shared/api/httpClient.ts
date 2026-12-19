const apiBaseUrl = (process.env.EXPO_PUBLIC_API_BASE_URL ?? '').trim().replace(/\/+$/, '');

export async function fetchMobileJson<TResponse>(
  path: string,
  params?: Record<string, string | number | undefined>,
): Promise<TResponse> {
  const query = new URLSearchParams();
  if (params) {
    for (const [key, value] of Object.entries(params)) {
      if (value !== undefined && String(value).trim() !== '') {
        query.set(key, String(value));
      }
    }
  }

  const suffix = query.toString() ? `${path}?${query.toString()}` : path;
  const url = `${apiBaseUrl}${suffix}`;
  const response = await fetch(url, { headers: { Accept: 'application/json' } });

  if (!response.ok) {
    throw new Error(`HTTP_${response.status}`);
  }

  return (await response.json()) as TResponse;
}
