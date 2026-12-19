import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { requestApi, type Params } from './httpClient';

export function resource<T>(path: string) {
  return { path, fetch: (params?: Params, signal?: AbortSignal) => requestApi<T>(path, {params, signal}) };
}

export function useResource<T>(source: ReturnType<typeof resource<T>>, params?: Params, enabled = true, refetchInterval?: number) {
  return useQuery({
    queryKey: [source.path, params],
    queryFn: ({ signal }) => source.fetch(params, signal),
    enabled, refetchInterval,
  });
}

export function useAction<Input, Output>(action: (input: Input) => Promise<Output>, refresh: string[] = []) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: action,
    onSuccess: () => {
      if (refresh.length) void client.invalidateQueries({
        predicate: query => refresh.some(prefix => String(query.queryKey[0]).startsWith(prefix)),
      });
    },
  });
}
