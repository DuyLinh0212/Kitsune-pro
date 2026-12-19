import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AssessmentPage } from '@/pages/assessments/ui/AssessmentPage';
import { CommunityPage } from '@/pages/community/ui/CommunityPage';
import { DictionaryPage } from '@/pages/dictionary/ui/DictionaryPage';
import { HomePage } from '@/pages/home/ui/HomePage';
import { LearningPage } from '@/pages/learning/ui/LearningPage';
import { UserRoutePath } from '@/shared/config/enums';
import { I18nProvider } from '@/shared/i18n/I18nContext';
import { AppShell } from '@/widgets/app-shell/ui/AppShell';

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
      <I18nProvider>
        <BrowserRouter>
          <AppShell>
            <Routes>
              <Route path={UserRoutePath.Home} element={<HomePage />} />
              <Route path={UserRoutePath.Dictionary} element={<DictionaryPage />} />
              <Route path={UserRoutePath.Learning} element={<LearningPage />} />
              <Route path={UserRoutePath.Assessments} element={<AssessmentPage />} />
              <Route path={UserRoutePath.Community} element={<CommunityPage />} />
              <Route path="*" element={<Navigate to={UserRoutePath.Home} replace />} />
            </Routes>
          </AppShell>
        </BrowserRouter>
      </I18nProvider>
    </QueryClientProvider>
  );
}
