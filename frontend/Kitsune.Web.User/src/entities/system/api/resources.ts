import { resource } from '@/shared/api';
import type { GlobalSearchResponse } from '../model/types';

export const globalSearch = resource<GlobalSearchResponse>('/api/system/search');
