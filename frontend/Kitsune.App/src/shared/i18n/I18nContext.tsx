import React, { createContext, useContext, useMemo, useState } from 'react';
import { SupportedLocale } from '../config/enums';
import { MOBILE_MESSAGES, type MobileMessages } from './messages';

interface MobileI18nContextValue {
  locale: SupportedLocale;
  messages: MobileMessages;
  changeLocale: (next: SupportedLocale) => void;
}

const MobileI18nContext = createContext<MobileI18nContextValue | null>(null);

export function MobileI18nProvider({ children }: { children: React.ReactNode }) {
  const [locale, setLocale] = useState<SupportedLocale>(SupportedLocale.Vietnamese);

  const value = useMemo(
    () => ({
      locale,
      messages: MOBILE_MESSAGES[locale],
      changeLocale: setLocale,
    }),
    [locale],
  );

  return <MobileI18nContext.Provider value={value}>{children}</MobileI18nContext.Provider>;
}

export function useMobileI18n(): MobileI18nContextValue {
  const context = useContext(MobileI18nContext);
  if (!context) {
    throw new Error('useMobileI18n must be used within MobileI18nProvider');
  }
  return context;
}
