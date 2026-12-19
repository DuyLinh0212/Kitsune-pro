import { useState, useEffect } from 'react';
import { searchDelay } from '../config';

export function useDelayedValue(value:string) {
  const [keyword,setKeyword]=useState(value.trim());
  useEffect(()=>{ const timer=setTimeout(()=>setKeyword(value.trim()),searchDelay);return ()=>clearTimeout(timer) },[value]);
  return keyword;
}
export function shuffleItems<T>(items:readonly T[]) {
  const copy=[...items];
  for(let i=copy.length-1;i>0;i--){
    const j=Math.floor(Math.random()*(i+1));
    [copy[i],copy[j]]=[copy[j],copy[i]];
  }
  return copy;
}
export function formatDuration(seconds:number) {
  return [Math.floor(seconds/60),seconds%60].map(n=>String(n).padStart(2,'0')).join(':');
}
export function getFormText(data:FormData,key:string) {
  return String(data.get(key)??'').trim();
}
export function parseId(value?:string|null) {
  const id=Number(value);
  return Number.isSafeInteger(id)&&id>0?id:undefined;
}
