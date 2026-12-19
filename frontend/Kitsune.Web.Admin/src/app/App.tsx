import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import {
  AdminAssessmentsPage,
  AdminCommunityPage,
  AdminLearningPage,
} from '@/pages/content/ui/AdminContentPages';
import { DashboardPage } from '@/pages/dashboard/ui/DashboardPage';
import { AdminDictionaryPage } from '@/pages/dictionary/ui/AdminDictionaryPage';
import { UsersPage } from '@/pages/users/ui/UsersPage';
import { AdminRoutePath } from '@/shared/config/enums';
import { AdminI18nProvider } from '@/shared/i18n/I18nContext';
import { AdminShell } from '@/widgets/admin-shell/ui/AdminShell';

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      refetchOnWindowFocus: false,
      retry: 1,
    },
  },
});

export function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <AdminI18nProvider>
        <BrowserRouter>
          <AdminShell>
            <Routes>
              <Route path={AdminRoutePath.Dashboard} element={<DashboardPage />} />
              <Route path={AdminRoutePath.Users} element={<UsersPage />} />
              <Route path={AdminRoutePath.Dictionary} element={<AdminDictionaryPage />} />
              <Route path={AdminRoutePath.Learning} element={<AdminLearningPage />} />
              <Route path={AdminRoutePath.Assessments} element={<AdminAssessmentsPage />} />
              <Route path={AdminRoutePath.Community} element={<AdminCommunityPage />} />
              <Route path="*" element={<Navigate to={AdminRoutePath.Dashboard} replace />} />
            </Routes>
          </AdminShell>
        </BrowserRouter>
      </AdminI18nProvider>
    </QueryClientProvider>
  );
}
