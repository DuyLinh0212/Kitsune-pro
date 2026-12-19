import { useI18n } from '../../i18n/I18nContext';
import { EmptyTrayIcon } from '../icons/KitsuneIcons';

export function EmptyState() {
  const { messages } = useI18n();

  return (
    <div className="kitsune-empty-state" role="status">
      <div className="kitsune-empty-state__icon">
        <EmptyTrayIcon size={34} />
      </div>
      <p className="kitsune-empty-state__label">{messages.emptyData}</p>
    </div>
  );
}
