import { useAdminI18n } from '../../i18n/I18nContext';
import { EmptyTrayIcon } from '../icons/AdminIcons';

export function EmptyState() {
  const { messages } = useAdminI18n();
  return (
    <div className="admin-empty-state" role="status">
      <div className="admin-empty-state__icon">
        <EmptyTrayIcon size={32} />
      </div>
      <p>{messages.emptyData}</p>
    </div>
  );
}
