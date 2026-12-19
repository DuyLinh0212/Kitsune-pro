import { useSyncExternalStore } from 'react';

const key = 'kitsune.web.user.session';
type Session = { accessToken: string; expiresAtUtc: string };

function readSession(): Session | null {
  try {
    const value = JSON.parse(sessionStorage.getItem(key) ?? localStorage.getItem(key) ?? 'null');
    return value?.accessToken && Date.parse(value.expiresAtUtc) > Date.now() ? value : null;
  } catch { return null; }
}

let current = readSession();
const subscribers = new Set<() => void>();
let expiryTimer: number | undefined;

function syncSession() {
  current = readSession();
  clearTimeout(expiryTimer);
  if (current) {
    const remaining = Date.parse(current.expiresAtUtc) - Date.now();
    expiryTimer = window.setTimeout(syncSession, Math.min(remaining, 2_147_483_647));
  }
  subscribers.forEach(notify => notify());
}

syncSession();
window.addEventListener('storage', event => {
  if (event.key === key || !event.key) syncSession();
});

export function saveSession({accessToken, expiresAtUtc}: Session, remember: boolean) {
  sessionStorage.removeItem(key);
  localStorage.removeItem(key);
  (remember ? localStorage : sessionStorage).setItem(key, JSON.stringify({accessToken, expiresAtUtc}));
  syncSession();
}

export function clearSession() {
  if (sessionStorage.getItem(key)) sessionStorage.removeItem(key);
  else localStorage.removeItem(key);
  syncSession();
}

export function getAccessToken() { return current?.accessToken; }
export function useSession() {
  return useSyncExternalStore(notify => {
    subscribers.add(notify);
    return () => { subscribers.delete(notify); };
  }, getAccessToken);
}
