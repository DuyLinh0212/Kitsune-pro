import { useSearchParams } from 'react-router-dom';
import { useI18n } from '@/shared/i18n';
import { levels, pageSize } from '@/shared/config';
import { parseId,useDelayedValue } from '@/shared/lib';
import { SearchLensIcon } from '@/shared/ui';
import type { ReactNode } from 'react';

export function useFilters() {
 const [search,setSearch]=useSearchParams();
 const text=search.get('q')??'';
 const keyword=useDelayedValue(text);
 const page=parseId(search.get('page'))??1;
 const level=Number(search.get('level'))||undefined;
 function update(key:string,value:string|number) {
  setSearch(prev=>{
   const next=new URLSearchParams(prev);
   if(value) next.set(key,String(value)); else next.delete(key);
   if(key!=='page') next.delete('page');
   next.delete('selected');
   return next;
  },{replace:true});
 }
 return {text,page,level,update,params:{keyword,page,pageSize},setPage:(n:number)=>update('page',n)};
}
export function LevelSelect({level,onChange}:{level?:number;onChange:(value:number)=>void}) {
 const {messages:m}=useI18n();
 return <select aria-label={m.grammar.level} value={level??0} onChange={e=>onChange(Number(e.target.value))}>
 <option value={0}>{m.vocab.allLevels}</option>{levels.map(n=><option key={n} value={n}>N{n}</option>)}</select>;
}
export function FilterToolbar({filters:f,placeholder,showLevel,children}:{filters:ReturnType<typeof useFilters>;placeholder?:string;showLevel?:boolean;children?:ReactNode}) {
 const {messages:m}=useI18n();
 return <div className="row tools">
 <label className="filter-search"><SearchLensIcon/><input type="search" value={f.text} aria-label={placeholder??m.common.search} placeholder={placeholder??m.common.search} onChange={e=>f.update('q',e.target.value)}/></label>
 {showLevel&&<LevelSelect level={f.level} onChange={n=>f.update('level',n)}/>}{children}</div>
}
