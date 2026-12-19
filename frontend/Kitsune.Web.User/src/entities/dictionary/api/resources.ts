import { requestApi, resource, type Page } from '@/shared/api';
import type { FolderItemCopyKind } from '@/shared/config';
import type { Language, Radical, VocabularyFolder, VocabularySummary, VocabularyDetail, KanjiSummary, KanjiDetail, GrammarPointSummary, BookmarkToggleResult, SrsCardMembership } from '../model/types';

export const dictionaryRoot = '/api/dictionary';
export const languages = resource<Language[]>(dictionaryRoot+'/languages');
export const radicals = resource<Radical[]>(dictionaryRoot+'/radicals');
export const folders = resource<VocabularyFolder[]>(dictionaryRoot+'/folders');
export const words = resource<Page<VocabularySummary>>(dictionaryRoot+'/vocabularies');
export const kanji = resource<Page<KanjiSummary>>(dictionaryRoot+'/kanji');
export const grammar = resource<Page<GrammarPointSummary>>(dictionaryRoot+'/grammar');
export const getWord = (id: number) => resource<VocabularyDetail>(words.path+'/'+id);
export const getKanji = (id: number) => resource<KanjiDetail>(kanji.path+'/'+id);
export const getGrammar = (id: number) => resource<GrammarPointSummary>(grammar.path+'/'+id);
export const getFolder = (id: number) => resource<VocabularyFolder>(folders.path+'/'+id);

type FolderInput = Pick<VocabularyFolder,'folderName'|'description'|'isPublic'>;
type WordInput = Pick<VocabularyDetail,'folderId'|'languageId'|'word'|'pronunciation'|'meaning'>;
export function saveFolder({id, ...body}: FolderInput & {id?: number}) {
  return requestApi<VocabularyFolder>(id ? getFolder(id).path : folders.path,{method:id?'PATCH':'POST',body});
}
export function removeFolder(id:number) { return requestApi<void>(getFolder(id).path,{method:'DELETE'}); }
export function saveWord({id,...body}: WordInput & {id?:number}) {
  return requestApi<VocabularyDetail>(id ? getWord(id).path : words.path,{method:id?'PATCH':'POST',body});
}
export function removeWord(id:number) { return requestApi<void>(getWord(id).path,{method:'DELETE'}); }
export function copyWord({folderId,...body}: Omit<WordInput,'languageId'> & {languageId?:number; itemKind:FolderItemCopyKind;sourceVocabularyId?:number;sourceKanjiId?:number}) {
  return requestApi<VocabularyDetail>(getFolder(folderId).path+'/vocabularies/copy',{method:'POST',body});
}
export function toggleBookmark(target: string) { return requestApi<BookmarkToggleResult>(target+'/bookmark/toggle',{method:'POST'}); }
export function addWordToReview(id:number) { return requestApi<SrsCardMembership>(getWord(id).path+'/srs',{method:'POST'}); }
