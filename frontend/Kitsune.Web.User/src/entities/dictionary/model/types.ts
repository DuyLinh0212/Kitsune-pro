export interface Language {
  id: number;
  languageCode: string;
  languageName: string;
  iconUrl: string | null;
  isActive: boolean;
}

export interface Radical {
  id: number;
  radicalCharacter: string;
  radicalName: string;
  englishName: string | null;
  description: string | null;
  kanjiCount: number;
}

export interface KanjiComponentChip {
  kanjiId: number;
  character: string;
  amHanViet: string;
  meaning: string;
  order: number;
}

export interface VocabularySummary {
  id: number;
  word: string;
  pronunciation: string | null;
  meaning: string;
  folderName: string | null;
  languageCode: string | null;
  folderId: number;
  languageId: number;
  isPinned: boolean;
  specificDataJson: string | null;
  kanjiComponents: KanjiComponentChip[] | null;
}

export interface VocabularyDetail {
  id: number;
  folderId: number;
  folderName: string | null;
  languageId: number;
  languageCode: string | null;
  word: string;
  pronunciation: string | null;
  meaning: string;
  specificDataJson: string | null;
  createdAt: string;
  isPinned: boolean;
  isInSrs: boolean;
  kanjiComponents: KanjiComponentChip[];
}

export interface VocabularyFolder {
  id: number;
  userId: number;
  folderName: string;
  description: string | null;
  isPublic: boolean;
  vocabularyCount: number;
  createdAt: string;
}

export interface KanjiSummary {
  id: number;
  character: string;
  onyomi: string | null;
  kunyomi: string | null;
  amHanViet: string;
  meaning: string;
  strokeCount: number;
  jlptLevel: number | null;
  radicalCharacter: string | null;
  radicalId: number | null;
  mnemonic: string | null;
  isBookmarked: boolean;
}

export interface KanjiStructureLink {
  kanjiId: number;
  character: string;
  amHanViet: string;
  meaning: string;
  sequence: number;
}

export interface KanjiDetail {
  id: number;
  radicalId: number | null;
  radicalCharacter: string | null;
  radicalName: string | null;
  character: string;
  onyomi: string | null;
  kunyomi: string | null;
  amHanViet: string;
  meaning: string;
  strokeCount: number;
  jlptLevel: number | null;
  mnemonic: string | null;
  isBookmarked: boolean;
  childComponents: KanjiStructureLink[];
  parentCompounds: KanjiStructureLink[];
}

export interface GrammarExample {
  id: number;
  japaneseText: string;
  reading: string | null;
  meaningVi: string | null;
  orderIndex: number;
}

export interface GrammarPointSummary {
  id: number;
  title: string;
  meaning: string;
  structure: string | null;
  jlptLevel: number | null;
  exampleCount: number;
  explanation: string | null;
  isDeleted: boolean;
  examples: GrammarExample[] | null;
}

export interface BookmarkToggleResult {
  isBookmarked: boolean;
}

export interface SrsCardMembership {
  isInSrs: boolean;
  cardId: number | null;
  boxLevel: number | null;
}
