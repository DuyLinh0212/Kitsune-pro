import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import {
  searchAdminExamsByFilter,
  searchAdminPostsByFilter,
  searchAdminTopicsByFilter,
} from '@/entities/admin/api/adminApi';
import { AdminFilterBar, AdminPaginationBar } from '@/features/filter-bar/ui/AdminFilterBar';
import { JlptLevel, TopicPublishFilter } from '@/shared/config/enums';
import { useAdminI18n } from '@/shared/i18n/I18nContext';
import { EmptyState } from '@/shared/ui/EmptyState/EmptyState';
import { LoadingFox } from '@/shared/ui/LoadingFox/LoadingFox';

export function AdminLearningPage() {
  const { messages } = useAdminI18n();
  const [keyword, setKeyword] = useState('');
  const [jlptLevel, setJlptLevel] = useState<JlptLevel>(JlptLevel.All);
  const [publishFilter, setPublishFilter] = useState<TopicPublishFilter>(TopicPublishFilter.All);
  const [page, setPage] = useState(1);

  const query = useQuery({
    queryKey: ['admin', 'topics', keyword, jlptLevel, publishFilter, page],
    queryFn: ({ signal }) => searchAdminTopicsByFilter(keyword, jlptLevel, publishFilter, page, signal),
  });

  return (
    <>
      <AdminFilterBar keyword={keyword} onKeywordChange={(v) => { setKeyword(v); setPage(1); }}>
        <select className="admin-select" value={jlptLevel} onChange={(e) => { setJlptLevel(Number(e.target.value) as JlptLevel); setPage(1); }}>
          <option value={JlptLevel.All}>{messages.filterAllLevels}</option>
          <option value={JlptLevel.N5}>N5</option>
          <option value={JlptLevel.N4}>N4</option>
          <option value={JlptLevel.N3}>N3</option>
          <option value={JlptLevel.N2}>N2</option>
          <option value={JlptLevel.N1}>N1</option>
        </select>
        <select className="admin-select" value={publishFilter} onChange={(e) => { setPublishFilter(e.target.value as TopicPublishFilter); setPage(1); }}>
          <option value={TopicPublishFilter.All}>{messages.filterPublishAll}</option>
          <option value={TopicPublishFilter.Published}>{messages.filterPublishPublished}</option>
          <option value={TopicPublishFilter.Draft}>{messages.filterPublishDraft}</option>
        </select>
      </AdminFilterBar>

      {query.isLoading ? <LoadingFox /> : query.data && query.data.items.length > 0 ? (
        <>
          <div className="admin-cards-grid">
            {query.data.items.map((topic) => (
              <article key={topic.id} className="admin-item-card">
                <div className="admin-item-card__head">
                  <strong>{topic.title}</strong>
                  <span className={topic.isPublished ? 'admin-badge admin-badge--active' : 'admin-badge'}>
                    {topic.isPublished ? messages.statusPublished : messages.statusDraft}
                  </span>
                </div>
                {topic.description ? <p className="admin-meta">{topic.description}</p> : null}
                <p className="admin-meta">{topic.lessonCount} {messages.lessonsUnit}</p>
              </article>
            ))}
          </div>
          <AdminPaginationBar page={page} totalPages={query.data.totalPages} onPageChange={setPage} />
        </>
      ) : <EmptyState />}
    </>
  );
}

export function AdminAssessmentsPage() {
  const { messages } = useAdminI18n();
  const [keyword, setKeyword] = useState('');
  const [jlptLevel, setJlptLevel] = useState<JlptLevel>(JlptLevel.All);
  const [page, setPage] = useState(1);

  const query = useQuery({
    queryKey: ['admin', 'exams', keyword, jlptLevel, page],
    queryFn: ({ signal }) => searchAdminExamsByFilter(keyword, jlptLevel, page, signal),
  });

  return (
    <>
      <AdminFilterBar keyword={keyword} onKeywordChange={(v) => { setKeyword(v); setPage(1); }}>
        <select className="admin-select" value={jlptLevel} onChange={(e) => { setJlptLevel(Number(e.target.value) as JlptLevel); setPage(1); }}>
          <option value={JlptLevel.All}>{messages.filterAllLevels}</option>
          <option value={JlptLevel.N5}>N5</option>
          <option value={JlptLevel.N4}>N4</option>
          <option value={JlptLevel.N3}>N3</option>
          <option value={JlptLevel.N2}>N2</option>
          <option value={JlptLevel.N1}>N1</option>
        </select>
      </AdminFilterBar>

      {query.isLoading ? <LoadingFox /> : query.data && query.data.items.length > 0 ? (
        <>
          <div className="admin-cards-grid">
            {query.data.items.map((exam) => (
              <article key={exam.id} className="admin-item-card">
                <div className="admin-item-card__head">
                  <strong>{exam.title}</strong>
                  {exam.jlptLevel ? <span className="admin-badge">N{exam.jlptLevel}</span> : null}
                </div>
                {exam.description ? <p className="admin-meta">{exam.description}</p> : null}
                <p className="admin-meta">{exam.questionCount} {messages.questionsUnit}</p>
              </article>
            ))}
          </div>
          <AdminPaginationBar page={page} totalPages={query.data.totalPages} onPageChange={setPage} />
        </>
      ) : <EmptyState />}
    </>
  );
}

export function AdminCommunityPage() {
  const { messages } = useAdminI18n();
  const [keyword, setKeyword] = useState('');
  const [page, setPage] = useState(1);

  const query = useQuery({
    queryKey: ['admin', 'posts', keyword, page],
    queryFn: ({ signal }) => searchAdminPostsByFilter(keyword, page, signal),
  });

  return (
    <>
      <AdminFilterBar keyword={keyword} onKeywordChange={(v) => { setKeyword(v); setPage(1); }} />

      {query.isLoading ? <LoadingFox /> : query.data && query.data.items.length > 0 ? (
        <>
          <div className="admin-cards-grid">
            {query.data.items.map((post) => (
              <article key={post.id} className="admin-item-card">
                <div className="admin-item-card__head">
                  <strong>{post.title}</strong>
                  <span className="admin-badge">{post.authorName}</span>
                </div>
                <p className="admin-meta">{post.excerpt}</p>
                <p className="admin-meta">
                  {post.likesCount} {messages.likesUnit} · {post.commentsCount} {messages.commentsUnit}
                </p>
              </article>
            ))}
          </div>
          <AdminPaginationBar page={page} totalPages={query.data.totalPages} onPageChange={setPage} />
        </>
      ) : <EmptyState />}
    </>
  );
}
