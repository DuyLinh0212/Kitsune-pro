import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { SupportedLocale } from '../config/enums';
import { MESSAGES, type MessageDictionary } from './messages';

interface I18nContextValue {
  locale: SupportedLocale;
  messages: MessageDictionary;
  changeLocale: (nextLocale: SupportedLocale) => void;
}

const STORAGE_KEY = 'kitsune.web.user.locale';

function resolveInitialLocale(): SupportedLocale {
  const saved = window.localStorage.getItem(STORAGE_KEY);
  if (saved === SupportedLocale.English || saved === SupportedLocale.Japanese || saved === SupportedLocale.Vietnamese) {
    return saved;
  }
  return SupportedLocale.Vietnamese;
}

const I18nContext = createContext<I18nContextValue | null>(null);

export function I18nProvider({ children }: { children: ReactNode }) {
  const [locale, setLocale] = useState<SupportedLocale>(resolveInitialLocale);

  useEffect(() => { document.documentElement.lang = locale; }, [locale]);
  const changeLocale = (nextLocale: SupportedLocale) => {
    setLocale(nextLocale);
    window.localStorage.setItem(STORAGE_KEY, nextLocale);
    document.documentElement.lang = nextLocale;
  };

  const value = useMemo<I18nContextValue>(
    () => ({
      locale,
      messages: MESSAGES[locale],
      changeLocale,
    }),
    [locale],
  );

  return <I18nContext.Provider value={value}>{children}</I18nContext.Provider>;
}

export function useI18n(): I18nContextValue {
  const context = useContext(I18nContext);
  if (!context) {
    throw new Error('useI18n must be used within I18nProvider');
  }
  return context;
}
