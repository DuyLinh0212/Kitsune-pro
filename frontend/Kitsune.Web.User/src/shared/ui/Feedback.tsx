import type { ReactNode } from 'react';
import type { UseQueryResult } from '@tanstack/react-query';
import { ApiError } from '../api';
import { useI18n } from '../i18n';
import { EmptyState } from './EmptyState/EmptyState';
import { LoadingFox } from './LoadingFox/LoadingFox';

export function ErrorNotice({error, retry}: {error:unknown; retry?:()=>void}) {
  const {messages:m}=useI18n();
  if(!error) return null;
  let text = retry ? m.problem : m.failed;
  if(error instanceof ApiError) {
    if(error.status === 403) text=m.forbidden;
    if(error.status === 404) text=m.notFound;
    if(error.status === 409 || error.code?.includes('Duplicate')) text=m.conflict;
    if(error.status === 400) text=m.invalid;
    if(error.status === 401) text=m.badLogin;
    if(error.code==='Auth.InvalidOtp') text=m.otpInvalid;
    if(error.code==='Auth.PasswordResetRequired') text=m.resetNeeded;
  }
  return <div className="notice error" role="alert">{text} {retry && <button className="text-link" type="button" onClick={retry}>{m.common.retry}</button>}</div>;
}

export function QueryView<T>({query,children,compact=false}:{query:UseQueryResult<T>;children:(data:T)=>ReactNode;compact?:boolean}) {
  if(query.isPending) return <LoadingFox size={compact?36:110} message={compact?'':undefined}/>;
  if(query.isError) return <ErrorNotice error={query.error} retry={()=>void query.refetch()}/>;
  if(query.data==null || (Array.isArray(query.data)&&query.data.length===0)) return <EmptyState/>;
  return children(query.data);
}

export function Submit({busy,children,disabled}:{busy:boolean;children:ReactNode;disabled?:boolean}) {
  return <button type="submit" className="btn primary" disabled={disabled||busy}>{busy?<LoadingFox size={24} message=""/>:children}</button>;
}
