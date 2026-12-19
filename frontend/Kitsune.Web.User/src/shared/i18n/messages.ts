import type { SupportedLocale } from '../config';
import vi from './vi';
import en from './en';
import ja from './ja';

export type MessageDictionary = typeof vi;
export const MESSAGES: Record<SupportedLocale, MessageDictionary> = { vi, en, ja };
