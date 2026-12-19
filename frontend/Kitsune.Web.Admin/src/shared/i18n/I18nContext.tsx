import { createContext, useContext, useMemo, useState, type ReactNode } from 'react';
import { SupportedLocale } from '../config/enums';
import { ADMIN_MESSAGES, type AdminMessageDictionary } from './messages';

interface AdminI18nValue {
  locale: SupportedLocale;
  messages: AdminMessageDictionary;
  changeLocale: (nextLocale: SupportedLocale) => void;
}

const STORAGE_KEY = 'kitsune.web.admin.locale';

function resolveInitialLocale(): SupportedLocale {
  const saved = window.localStorage.getItem(STORAGE_KEY);
  if (saved === SupportedLocale.English || saved === SupportedLocale.Japanese || saved === SupportedLocale.Vietnamese) {
    return saved;
  }
  return SupportedLocale.Vietnamese;
}

const AdminI18nContext = createContext<AdminI18nValue | null>(null);

export function AdminI18nProvider({ children }: { children: ReactNode }) {
  const [locale, setLocale] = useState<SupportedLocale>(resolveInitialLocale);

  const changeLocale = (nextLocale: SupportedLocale) => {
    setLocale(nextLocale);
    window.localStorage.setItem(STORAGE_KEY, nextLocale);
    document.documentElement.lang = nextLocale;
  };

  const value = useMemo<AdminI18nValue>(
    () => ({
      locale,
      messages: ADMIN_MESSAGES[locale],
      changeLocale,
    }),
    [locale],
  );

  return <AdminI18nContext.Provider value={value}>{children}</AdminI18nContext.Provider>;
}

export function useAdminI18n(): AdminI18nValue {
  const context = useContext(AdminI18nContext);
  if (!context) {
    throw new Error('useAdminI18n must be used within AdminI18nProvider');
  }
  return context;
}
