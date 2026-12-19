import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { searchUsersByFilter } from '@/entities/admin/api/adminApi';
import { AdminFilterBar, AdminPaginationBar } from '@/features/filter-bar/ui/AdminFilterBar';
import { AccountStatusFilter } from '@/shared/config/enums';
import { useAdminI18n } from '@/shared/i18n/I18nContext';
import { EmptyState } from '@/shared/ui/EmptyState/EmptyState';
import { LoadingFox } from '@/shared/ui/LoadingFox/LoadingFox';

export function UsersPage() {
  const { messages } = useAdminI18n();
  const [keyword, setKeyword] = useState('');
  const [status, setStatus] = useState<AccountStatusFilter>(AccountStatusFilter.All);
  const [page, setPage] = useState(1);

  const usersQuery = useQuery({
    queryKey: ['admin', 'users', keyword, status, page],
    queryFn: ({ signal }) => searchUsersByFilter(keyword, status, page, signal),
  });

  return (
    <>
      <AdminFilterBar
        keyword={keyword}
        onKeywordChange={(value) => {
          setKeyword(value);
          setPage(1);
        }}
      >
        <select
          className="admin-select"
          value={status}
          onChange={(event) => {
            setStatus(event.target.value as AccountStatusFilter);
            setPage(1);
          }}
        >
          <option value={AccountStatusFilter.All}>{messages.filterStatusAll}</option>
          <option value={AccountStatusFilter.Active}>{messages.filterStatusActive}</option>
          <option value={AccountStatusFilter.Inactive}>{messages.filterStatusInactive}</option>
        </select>
      </AdminFilterBar>

      {usersQuery.isLoading ? (
        <LoadingFox />
      ) : usersQuery.data && usersQuery.data.items.length > 0 ? (
        <>
          <div className="admin-table-wrap">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>{messages.colUser}</th>
                  <th>{messages.colEmail}</th>
                  <th>{messages.colRoles}</th>
                  <th>{messages.colStatus}</th>
                </tr>
              </thead>
              <tbody>
                {usersQuery.data.items.map((user) => (
                  <tr key={user.id}>
                    <td>{user.fullName || user.username}</td>
                    <td>{user.email}</td>
                    <td>{user.roles.join(', ')}</td>
                    <td>
                      <span className={user.isActive ? 'admin-badge admin-badge--active' : 'admin-badge admin-badge--inactive'}>
                        {user.isActive ? messages.statusActive : messages.statusInactive}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <AdminPaginationBar page={page} totalPages={usersQuery.data.totalPages} onPageChange={setPage} />
        </>
      ) : (
        <EmptyState />
      )}
    </>
  );
}
