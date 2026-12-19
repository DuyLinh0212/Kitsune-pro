import { useI18n } from '@/shared/i18n';

interface PaginationBarProps {
  page: number;
  totalPages: number;
  onPageChange: (nextPage: number) => void;
}

export function PaginationBar({ page, totalPages, onPageChange }: PaginationBarProps) {
  const { messages } = useI18n();

  if (totalPages <= 1) {
    return null;
  }

  return (
    <div className="kitsune-pagination">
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
