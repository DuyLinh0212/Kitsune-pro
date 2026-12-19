import { useQuery } from '@tanstack/react-query';
import { getAdminOverviewMetrics } from '@/entities/admin/api/adminApi';
import { useAdminI18n } from '@/shared/i18n/I18nContext';
import { EmptyState } from '@/shared/ui/EmptyState/EmptyState';
import { LoadingFox } from '@/shared/ui/LoadingFox/LoadingFox';

export function DashboardPage() {
  const { messages } = useAdminI18n();
  const overviewQuery = useQuery({
    queryKey: ['admin', 'overview'],
    queryFn: ({ signal }) => getAdminOverviewMetrics(signal),
  });

  if (overviewQuery.isLoading) {
    return <LoadingFox />;
  }

  const data = overviewQuery.data;
  if (!data) {
    return <EmptyState />;
  }

  const cards = [
    { label: messages.metricUsers, value: data.totalUsers },
    { label: messages.metricVocabularies, value: data.totalVocabularies },
    { label: messages.metricKanji, value: data.totalKanji },
    { label: messages.metricGrammar, value: data.totalGrammarPoints },
    { label: messages.metricTopics, value: data.totalTopics },
    { label: messages.metricLessons, value: data.totalLessons },
    { label: messages.metricExams, value: data.totalExams },
    { label: messages.metricQuizzes, value: data.totalQuizzes },
    { label: messages.metricPosts, value: data.totalPosts },
  ];

  return (
    <section className="admin-kpi-grid">
      {cards.map((card) => (
        <article key={card.label} className="admin-kpi-card">
          <span>{card.label}</span>
          <strong>{card.value.toLocaleString()}</strong>
        </article>
      ))}
    </section>
  );
}
