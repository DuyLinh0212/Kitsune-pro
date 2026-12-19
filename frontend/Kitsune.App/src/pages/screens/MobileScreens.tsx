import React, { useEffect, useState } from 'react';
import { Pressable, ScrollView, StyleSheet, Text, TextInput, View } from 'react-native';
import {
  getMobileOverviewMetrics,
  searchMobileKanjiByFilter,
  searchMobilePostsByFilter,
  searchMobileTopicsByFilter,
  searchMobileVocabulariesByFilter,
  type MobileKanjiItem,
  type MobileOverviewMetrics,
  type MobilePostItem,
  type MobileTopicItem,
  type MobileVocabularyItem,
} from '@/entities/kitsune/api/mobileApi';
import { DictionaryCategory, JlptLevel } from '@/shared/config/enums';
import { KITSUNE_THEME } from '@/shared/config/theme';
import { useMobileI18n } from '@/shared/i18n/I18nContext';
import { EmptyState } from '@/shared/ui/EmptyState';
import { LoadingFox } from '@/shared/ui/LoadingFox';
import { SearchLensSvg } from '@/shared/ui/icons/MobileIcons';

export function HomeScreen() {
  const { messages } = useMobileI18n();
  const [loading, setLoading] = useState(true);
  const [metrics, setMetrics] = useState<MobileOverviewMetrics | null>(null);

  useEffect(() => {
    let active = true;
    getMobileOverviewMetrics()
      .then((data) => {
        if (active) setMetrics(data);
      })
      .catch(() => {
        if (active) setMetrics(null);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  if (loading) {
    return <LoadingFox />;
  }

  if (!metrics) {
    return <EmptyState />;
  }

  const tiles = [
    { label: messages.metricVocab, value: metrics.totalVocabularies },
    { label: messages.metricKanji, value: metrics.totalKanji },
    { label: messages.metricGrammar, value: metrics.totalGrammarPoints },
    { label: messages.metricTopics, value: metrics.totalTopics },
  ];

  return (
    <ScrollView contentContainerStyle={styles.content}>
      <View style={styles.grid}>
        {tiles.map((tile) => (
          <View key={tile.label} style={styles.metricCard}>
            <Text style={styles.metaText}>{tile.label}</Text>
            <Text style={styles.metricValue}>{tile.value.toLocaleString()}</Text>
          </View>
        ))}
      </View>
    </ScrollView>
  );
}

export function DictionaryScreen() {
  const { messages } = useMobileI18n();
  const [category, setCategory] = useState<DictionaryCategory>(DictionaryCategory.Vocabulary);
  const [keyword, setKeyword] = useState('');
  const [jlptLevel, setJlptLevel] = useState<JlptLevel>(JlptLevel.All);
  const [loading, setLoading] = useState(true);
  const [vocabItems, setVocabItems] = useState<MobileVocabularyItem[]>([]);
  const [kanjiItems, setKanjiItems] = useState<MobileKanjiItem[]>([]);

  useEffect(() => {
    let active = true;
    setLoading(true);
    if (category === DictionaryCategory.Vocabulary) {
      searchMobileVocabulariesByFilter(keyword)
        .then((res) => { if (active) setVocabItems(res.items); })
        .catch(() => { if (active) setVocabItems([]); })
        .finally(() => { if (active) setLoading(false); });
    } else {
      searchMobileKanjiByFilter(keyword, jlptLevel)
        .then((res) => { if (active) setKanjiItems(res.items); })
        .catch(() => { if (active) setKanjiItems([]); })
        .finally(() => { if (active) setLoading(false); });
    }
    return () => { active = false; };
  }, [category, keyword, jlptLevel]);

  return (
    <ScrollView contentContainerStyle={styles.content}>
      <View style={styles.row}>
        <Pressable
          style={[styles.chip, category === DictionaryCategory.Vocabulary && styles.chipActive]}
          onPress={() => setCategory(DictionaryCategory.Vocabulary)}
        >
          <Text style={[styles.chipText, category === DictionaryCategory.Vocabulary && styles.chipTextActive]}>
            {messages.vocabTab}
          </Text>
        </Pressable>
        <Pressable
          style={[styles.chip, category === DictionaryCategory.Kanji && styles.chipActive]}
          onPress={() => setCategory(DictionaryCategory.Kanji)}
        >
          <Text style={[styles.chipText, category === DictionaryCategory.Kanji && styles.chipTextActive]}>
            {messages.kanjiTab}
          </Text>
        </Pressable>
      </View>

      <View style={styles.searchBox}>
        <SearchLensSvg color={KITSUNE_THEME.colors.inkSecondary} size={17} />
        <TextInput
          style={styles.searchInput}
          value={keyword}
          placeholder={messages.searchPlaceholder}
          placeholderTextColor={KITSUNE_THEME.colors.inkSecondary}
          onChangeText={setKeyword}
        />
      </View>

      {category === DictionaryCategory.Kanji ? (
        <View style={styles.row}>
          {[JlptLevel.All, JlptLevel.N5, JlptLevel.N4, JlptLevel.N3, JlptLevel.N2, JlptLevel.N1].map((lvl) => (
            <Pressable
              key={lvl}
              style={[styles.chip, jlptLevel === lvl && styles.chipActive]}
              onPress={() => setJlptLevel(lvl)}
            >
              <Text style={[styles.chipText, jlptLevel === lvl && styles.chipTextActive]}>
                {lvl === JlptLevel.All ? messages.filterAllLevels : `N${lvl}`}
              </Text>
            </Pressable>
          ))}
        </View>
      ) : null}

      {loading ? <LoadingFox /> : category === DictionaryCategory.Vocabulary ? (
        vocabItems.length > 0 ? (
          vocabItems.map((item) => (
            <View key={item.id} style={styles.card}>
              <Text style={styles.cardTitle}>{item.word}</Text>
              {item.pronunciation ? <Text style={styles.metaText}>{item.pronunciation}</Text> : null}
              <Text style={styles.metaText}>{item.meaning}</Text>
            </View>
          ))
        ) : <EmptyState />
      ) : kanjiItems.length > 0 ? (
        kanjiItems.map((item) => (
          <View key={item.id} style={styles.card}>
            <Text style={styles.kanjiChar}>{item.character}</Text>
            <Text style={styles.cardTitle}>{item.amHanViet}</Text>
            <Text style={styles.metaText}>{item.meaning} · {item.strokeCount} {messages.strokesUnit}</Text>
          </View>
        ))
      ) : <EmptyState />}
    </ScrollView>
  );
}

export function LearningScreen() {
  const { messages } = useMobileI18n();
  const [keyword, setKeyword] = useState('');
  const [loading, setLoading] = useState(true);
  const [topics, setTopics] = useState<MobileTopicItem[]>([]);

  useEffect(() => {
    let active = true;
    setLoading(true);
    searchMobileTopicsByFilter(keyword, JlptLevel.All)
      .then((res) => { if (active) setTopics(res.items); })
      .catch(() => { if (active) setTopics([]); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [keyword]);

  return (
    <ScrollView contentContainerStyle={styles.content}>
      <View style={styles.searchBox}>
        <SearchLensSvg color={KITSUNE_THEME.colors.inkSecondary} size={17} />
        <TextInput
          style={styles.searchInput}
          value={keyword}
          placeholder={messages.searchPlaceholder}
          placeholderTextColor={KITSUNE_THEME.colors.inkSecondary}
          onChangeText={setKeyword}
        />
      </View>
      {loading ? <LoadingFox /> : topics.length > 0 ? topics.map((topic) => (
        <View key={topic.id} style={styles.card}>
          <Text style={styles.cardTitle}>{topic.title}</Text>
          <Text style={styles.metaText}>{topic.lessonCount} {messages.lessonsUnit}</Text>
        </View>
      )) : <EmptyState />}
    </ScrollView>
  );
}

export function CommunityScreen() {
  const { messages } = useMobileI18n();
  const [keyword, setKeyword] = useState('');
  const [loading, setLoading] = useState(true);
  const [posts, setPosts] = useState<MobilePostItem[]>([]);

  useEffect(() => {
    let active = true;
    setLoading(true);
    searchMobilePostsByFilter(keyword)
      .then((res) => { if (active) setPosts(res.items); })
      .catch(() => { if (active) setPosts([]); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [keyword]);

  return (
    <ScrollView contentContainerStyle={styles.content}>
      <View style={styles.searchBox}>
        <SearchLensSvg color={KITSUNE_THEME.colors.inkSecondary} size={17} />
        <TextInput
          style={styles.searchInput}
          value={keyword}
          placeholder={messages.searchPlaceholder}
          placeholderTextColor={KITSUNE_THEME.colors.inkSecondary}
          onChangeText={setKeyword}
        />
      </View>
      {loading ? <LoadingFox /> : posts.length > 0 ? posts.map((post) => (
        <View key={post.id} style={styles.card}>
          <Text style={styles.cardTitle}>{post.title}</Text>
          <Text style={styles.metaText}>{post.excerpt}</Text>
          <Text style={styles.metaText}>{post.authorName} · {post.likesCount} {messages.likesUnit}</Text>
        </View>
      )) : <EmptyState />}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  content: {
    padding: 16,
    gap: 12,
  },
  grid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 12,
  },
  metricCard: {
    width: '47%',
    padding: 16,
    borderRadius: KITSUNE_THEME.radius.card,
    borderWidth: 1,
    borderColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
    gap: 6,
  },
  metricValue: {
    fontSize: 24,
    fontWeight: '800',
    color: KITSUNE_THEME.colors.inkPrimary,
  },
  row: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  chip: {
    paddingHorizontal: 14,
    paddingVertical: 8,
    borderRadius: 12,
    borderWidth: 1,
    borderColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
  },
  chipActive: {
    backgroundColor: KITSUNE_THEME.colors.accentPrimary,
    borderColor: KITSUNE_THEME.colors.accentPrimary,
  },
  chipText: {
    fontSize: 13,
    fontWeight: '700',
    color: KITSUNE_THEME.colors.inkSidebar,
  },
  chipTextActive: {
    color: '#FFFDF8',
  },
  searchBox: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 10,
    paddingHorizontal: 14,
    height: 46,
    borderRadius: KITSUNE_THEME.radius.control,
    borderWidth: 1,
    borderColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
  },
  searchInput: {
    flex: 1,
    fontSize: 14,
    color: KITSUNE_THEME.colors.inkPrimary,
  },
  card: {
    padding: 16,
    borderRadius: 18,
    borderWidth: 1,
    borderColor: KITSUNE_THEME.colors.borderWarm,
    backgroundColor: KITSUNE_THEME.colors.surfaceCard,
    gap: 6,
  },
  cardTitle: {
    fontSize: 16,
    fontWeight: '700',
    color: KITSUNE_THEME.colors.inkPrimary,
  },
  kanjiChar: {
    fontSize: 30,
    fontWeight: '800',
    color: KITSUNE_THEME.colors.accentPrimary,
  },
  metaText: {
    fontSize: 13,
    color: KITSUNE_THEME.colors.inkSecondary,
  },
});
