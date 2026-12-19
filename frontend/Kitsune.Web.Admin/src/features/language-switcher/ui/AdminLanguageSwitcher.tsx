import { SupportedLocale } from '@/shared/config/enums';
import { useAdminI18n } from '@/shared/i18n/I18nContext';
import { GlobeLanguageIcon } from '@/shared/ui/icons/AdminIcons';

const LOCALE_LABELS: Record<SupportedLocale, string> = {
  [SupportedLocale.Vietnamese]: 'VN VI',
  [SupportedLocale.English]: 'EN US',
  [SupportedLocale.Japanese]: 'JP JA',
};

export function AdminLanguageSwitcher() {
  const { locale, changeLocale } = useAdminI18n();
  return (
    <label className="admin-lang-select">
      <GlobeLanguageIcon size={15} />
      <select
        aria-label="Language"
        value={locale}
        onChange={(event) => changeLocale(event.target.value as SupportedLocale)}
      >
        {Object.values(SupportedLocale).map((code) => (
          <option key={code} value={code}>
            {LOCALE_LABELS[code]}
          </option>
        ))}
      </select>
    </label>
  );
}
