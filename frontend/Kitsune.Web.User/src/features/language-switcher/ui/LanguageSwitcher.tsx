import { SupportedLocale } from '@/shared/config';
import { useI18n } from '@/shared/i18n';
import { GlobeLanguageIcon } from '@/shared/ui';
const names={vi:'Tiếng Việt',en:'English',ja:'日本語'};
export function LanguageSwitcher({compact=false}:{compact?:boolean}) {
 const {locale,changeLocale,messages:m}=useI18n();
 return <label className="language-select"><GlobeLanguageIcon/><select aria-label={m.displayLanguage} value={locale} onChange={e=>changeLocale(e.target.value as SupportedLocale)}>
 {Object.values(SupportedLocale).map(l=><option value={l} key={l}>{compact?l.toUpperCase():names[l]}</option>)}
 </select></label>
}
