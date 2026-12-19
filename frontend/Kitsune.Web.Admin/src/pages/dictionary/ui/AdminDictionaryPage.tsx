import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import {
  searchAdminGrammarByFilter,
  searchAdminKanjiByFilter,
  searchAdminVocabulariesByFilter,
} from '@/entities/admin/api/adminApi';
import { AdminFilterBar, AdminPaginationBar } from '@/features/filter-bar/ui/AdminFilterBar';
import { DictionaryCategory, JlptLevel } from '@/shared/config/enums';
import { useAdminI18n } from '@/shared/i18n/I18nContext';
import { EmptyState } from '@/shared/ui/EmptyState/EmptyState';
import { LoadingFox } from '@/shared/ui/LoadingFox/LoadingFox';

export function AdminDictionaryPage() {
  const { messages } = useAdminI18n();
  const [category, setCategory] = useState<DictionaryCategory>(DictionaryCategory.Vocabulary);
  const [keyword, setKeyword] = useState('');
  const [jlptLevel, setJlptLevel] = useState<JlptLevel>(JlptLevel.All);
  const [page, setPage] = useState(1);

  const vocabQuery = useQuery({
    queryKey: ['admin', 'vocab', keyword, page],
    queryFn: ({ signal }) => searchAdminVocabulariesByFilter(keyword, page, signal),
    enabled: category === DictionaryCategory.Vocabulary,
  });

  const kanjiQuery = useQuery({
    queryKey: ['admin', 'kanji', keyword, jlptLevel, page],
    queryFn: ({ signal }) => searchAdminKanjiByFilter(keyword, jlptLevel, page, signal),
    enabled: category === DictionaryCategory.Kanji,
  });

  const grammarQuery = useQuery({
    queryKey: ['admin', 'grammar', keyword, jlptLevel, page],
    queryFn: ({ signal }) => searchAdminGrammarByFilter(keyword, jlptLevel, page, signal),
    enabled: category === DictionaryCategory.Grammar,
  });

  const isLoading =
    (category === DictionaryCategory.Vocabulary && vocabQuery.isLoading) ||
    (category === DictionaryCategory.Kanji && kanjiQuery.isLoading) ||
    (category === DictionaryCategory.Grammar && grammarQuery.isLoading);

  return (
    <>
      <div className="admin-tabs">
        {([
          [DictionaryCategory.Vocabulary, messages.tabVocabulary],
          [DictionaryCategory.Kanji, messages.tabKanji],
          [DictionaryCategory.Grammar, messages.tabGrammar],
        ] as const).map(([cat, label]) => (
          <button
            key={cat}
            type="button"
            className={category === cat ? 'admin-tab-btn admin-tab-btn--active' : 'admin-tab-btn'}
            onClick={() => {
              setCategory(cat);
              setPage(1);
            }}
          >
            {label}
          </button>
        ))}
      </div>

      <AdminFilterBar
        keyword={keyword}
        onKeywordChange={(value) => {
          setKeyword(value);
          setPage(1);
        }}
      >
        {category !== DictionaryCategory.Vocabulary ? (
          <select
            className="admin-select"
            value={jlptLevel}
            onChange={(event) => {
              setJlptLevel(Number(event.target.value) as JlptLevel);
              setPage(1);
            }}
          >
            <option value={JlptLevel.All}>{messages.filterAllLevels}</option>
            <option value={JlptLevel.N5}>N5</option>
            <option value={JlptLevel.N4}>N4</option>
            <option value={JlptLevel.N3}>N3</option>
            <option value={JlptLevel.N2}>N2</option>
            <option value={JlptLevel.N1}>N1</option>
          </select>
        ) : null}
      </AdminFilterBar>

      {isLoading ? <LoadingFox /> : null}

      {!isLoading && category === DictionaryCategory.Vocabulary ? (
        vocabQuery.data && vocabQuery.data.items.length > 0 ? (
          <>
            <div className="admin-cards-grid">
              {vocabQuery.data.items.map((item) => (
                <article key={item.id} className="admin-item-card">
                  <div className="admin-item-card__head">
                    <strong>{item.word}</strong>
                    {item.languageCode ? <span className="admin-badge">{item.languageCode.toUpperCase()}</span> : null}
                  </div>
                  {item.pronunciation ? <p className="admin-meta">{item.pronunciation}</p> : null}
                  <p className="admin-meta">{item.meaning}</p>
                </article>
              ))}
            </div>
            <AdminPaginationBar page={page} totalPages={vocabQuery.data.totalPages} onPageChange={setPage} />
          </>
        ) : (
          <EmptyState />
        )
      ) : null}

      {!isLoading && category === DictionaryCategory.Kanji ? (
        kanjiQuery.data && kanjiQuery.data.items.length > 0 ? (
          <>
            <div className="admin-cards-grid">
              {kanjiQuery.data.items.map((item) => (
                <article key={item.id} className="admin-item-card">
                  <div className="admin-item-card__head">
                    <strong style={{ fontSize: 26, color: 'var(--accent-primary)' }}>{item.character}</strong>
                    {item.jlptLevel ? <span className="admin-badge">N{item.jlptLevel}</span> : null}
                  </div>
                  <strong>{item.amHanViet}</strong>
                  <p className="admin-meta">{item.meaning}</p>
                </article>
              ))}
            </div>
            <AdminPaginationBar page={page} totalPages={kanjiQuery.data.totalPages} onPageChange={setPage} />
          </>
        ) : (
          <EmptyState />
        )
      ) : null}

      {!isLoading && category === DictionaryCategory.Grammar ? (
        grammarQuery.data && grammarQuery.data.items.length > 0 ? (
          <>
            <div className="admin-cards-grid">
              {grammarQuery.data.items.map((item) => (
                <article key={item.id} className="admin-item-card">
                  <div className="admin-item-card__head">
                    <strong>{item.title}</strong>
                    {item.jlptLevel ? <span className="admin-badge">N{item.jlptLevel}</span> : null}
                  </div>
                  <p className="admin-meta">{item.meaning}</p>
                </article>
              ))}
            </div>
            <AdminPaginationBar page={page} totalPages={grammarQuery.data.totalPages} onPageChange={setPage} />
          </>
        ) : (
          <EmptyState />
        )
      ) : null}
    </>
  );
}
