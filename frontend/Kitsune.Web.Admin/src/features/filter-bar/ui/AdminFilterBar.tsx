import { useAdminI18n } from '@/shared/i18n/I18nContext';
import { SearchLensIcon } from '@/shared/ui/icons/AdminIcons';

interface AdminFilterBarProps {
  keyword: string;
  onKeywordChange: (value: string) => void;
  children?: React.ReactNode;
}

export function AdminFilterBar({ keyword, onKeywordChange, children }: AdminFilterBarProps) {
  const { messages } = useAdminI18n();
  return (
    <div className="admin-filter-bar">
      <div className="admin-search-input">
        <SearchLensIcon size={17} />
        <input
          type="search"
          value={keyword}
          placeholder={messages.filterKeywordPlaceholder}
          onChange={(event) => onKeywordChange(event.target.value)}
        />
      </div>
      {children}
    </div>
  );
}

interface AdminPaginationBarProps {
  page: number;
  totalPages: number;
  onPageChange: (nextPage: number) => void;
}

export function AdminPaginationBar({ page, totalPages, onPageChange }: AdminPaginationBarProps) {
  const { messages } = useAdminI18n();
  if (totalPages <= 1) {
    return null;
  }
  return (
    <div className="admin-pagination">
      <button type="button" disabled={page <= 1} onClick={() => onPageChange(page - 1)}>
        {messages.paginationPrev}
      </button>
      <span>
        {messages.paginationStatus} {page} / {totalPages}
      </span>
      <button type="button" disabled={page >= totalPages} onClick={() => onPageChange(page + 1)}>
        {messages.paginationNext}
      </button>
    </div>
  );
}
