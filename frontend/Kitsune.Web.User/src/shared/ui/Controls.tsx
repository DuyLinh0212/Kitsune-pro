import { useEffect, useRef, useState, type ReactNode } from 'react';
import { useI18n } from '../i18n';
import { StudyIcon } from './icons/StudyIcon';

export function Modal({title,onClose,children}:{title:string;onClose:()=>void;children:ReactNode}) {
  const ref=useRef<HTMLDialogElement>(null);
  const {messages:m}=useI18n();
  useEffect(()=>{const el=ref.current!;el.showModal();return ()=>el.close()},[]);
  return <dialog aria-label={title} ref={ref} onCancel={onClose} className="panel dialog">
    <header className="row spread"><h2>{title}</h2><button className="icon-btn" type="button" onClick={onClose} aria-label={m.common.close}><StudyIcon name="close"/></button></header>
    {children}
  </dialog>;
}
export function Avatar({name,url}:{name:string;url?:string|null}) {
  const [failed,setFailed]=useState('');
  const initials=name.trim().split(/\s+/).slice(-2).map(part=>part[0]).join('').toUpperCase();
  return url && url!==failed ? <img className="user-avatar-img" referrerPolicy="no-referrer" src={url} alt={name} onError={()=>setFailed(url)}/> : <span className="user-avatar" aria-label={name}>{initials}</span>;
}
export function speakJapanese(value:string) {
  if(!window.speechSynthesis) return;
  const speech=new SpeechSynthesisUtterance(value);
  speech.lang='ja-JP';
  window.speechSynthesis.cancel();
  window.speechSynthesis.speak(speech);
}
export function Speak({value}:{value:string}) {
  const {messages:m}=useI18n();
  if(!window.speechSynthesis) return null;
  return <button type="button" className="icon-btn" aria-label={m.vocab.pronounce} title={m.vocab.pronounce} onClick={()=>speakJapanese(value)}><StudyIcon name="audio"/></button>;
}
export function Meter({value,label}:{value:number;label:string}) {
  return <progress max={100} value={value} aria-label={label}/>;
}
export function LocalDate({date}:{date:string}) {
  const {locale}=useI18n();
  return <time dateTime={date}>{new Date(date).toLocaleDateString(locale,{dateStyle:'medium'})}</time>;
}
