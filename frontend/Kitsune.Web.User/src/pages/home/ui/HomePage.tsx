import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getSystemOverviewMetrics } from '@/entities/kitsune/api/kitsuneApi';
import { UserRoutePath } from '@/shared/config/enums';
import { useI18n } from '@/shared/i18n/I18nContext';
import { EmptyState } from '@/shared/ui/EmptyState/EmptyState';
import { LoadingFox } from '@/shared/ui/LoadingFox/LoadingFox';
import { ArrowRightIcon } from '@/shared/ui/icons/KitsuneIcons';

export function HomePage() {
  const { messages } = useI18n();
  const navigate = useNavigate();

  const overviewQuery = useQuery({
    queryKey: ['system', 'overview'],
    queryFn: ({ signal }) => getSystemOverviewMetrics(signal),
  });

  if (overviewQuery.isLoading) {
    return <LoadingFox />;
  }

  const metrics = overviewQuery.data;

  return (
    <>
      <section className="kitsune-ritual-grid">
        <div className="kitsune-hero-card">
          <div>
            <span className="kitsune-kicker">{messages.ritualKicker}</span>
            <h2>{messages.ritualHeadline}</h2>
            <button
              type="button"
              className="kitsune-cta-btn"
              onClick={() => navigate(UserRoutePath.Dictionary)}
            >
              <span>{messages.ritualAction}</span>
              <ArrowRightIcon size={18} />
            </button>
          </div>
          <LoadingFox size={128} message="" />
        </div>

        <div className="kitsune-card">
          <span className="kitsune-kicker">{messages.weeklyKicker}</span>
          <h3 style={{ margin: '6px 0 12px', fontSize: 20 }}>{messages.weeklyTitle}</h3>
          <p className="kitsune-item-meta">{messages.weeklyNote}</p>
        </div>
      </section>

      {!metrics ? (
        <EmptyState />
      ) : (
        <section className="kitsune-metrics-grid">
          <div className="kitsune-metric-tile">
            <span>{messages.metricVocabularies}</span>
            <strong>{metrics.totalVocabularies.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricKanji}</span>
            <strong>{metrics.totalKanji.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricGrammar}</span>
            <strong>{metrics.totalGrammarPoints.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricTopics}</span>
            <strong>{metrics.totalTopics.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricLessons}</span>
            <strong>{metrics.totalLessons.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricExams}</span>
            <strong>{metrics.totalExams.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricQuizzes}</span>
            <strong>{metrics.totalQuizzes.toLocaleString()}</strong>
          </div>
          <div className="kitsune-metric-tile">
            <span>{messages.metricPosts}</span>
            <strong>{metrics.totalPosts.toLocaleString()}</strong>
          </div>
        </section>
      )}
    </>
  );
}
