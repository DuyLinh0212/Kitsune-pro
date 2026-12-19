import { useEffect, useState } from 'react';
import Lottie from 'lottie-react';
import { useI18n } from '../../i18n/I18nContext';
import './LoadingFox.css';

interface LoadingFoxProps {
  message?: string;
  size?: number;
}

let cachedAnimationData: object | null = null;

export function LoadingFox({ message, size = 140 }: LoadingFoxProps) {
  const { messages } = useI18n();
  const [animationData, setAnimationData] = useState<object | null>(cachedAnimationData);

  useEffect(() => {
    if (cachedAnimationData) {
      return;
    }

    let cancelled = false;
    fetch('/lottie/happy-fox.json')
      .then((res) => (res.ok ? res.json() : null))
      .then((json: object | null) => {
        if (json && !cancelled) {
          cachedAnimationData = json;
          setAnimationData(json);
        }
      })
      .catch(() => undefined);

    return () => {
      cancelled = true;
    };
  }, []);

  const displayMessage = message === undefined ? messages.loadingDefault : message;
  const isCompact = size <= 56 && !displayMessage;

  return (
    <div className={isCompact ? 'loading-fox loading-fox--compact' : 'loading-fox'} role="status" aria-live="polite">
      <div style={{ width: size, height: size }}>
        {animationData ? (
          <Lottie animationData={animationData} loop autoplay style={{ width: size, height: size }} />
        ) : (
          <img src="/LogoMark.png" alt="Kitsune" width={size} height={size} style={{ objectFit: 'contain' }} />
        )}
      </div>
      {displayMessage ? <p className="loading-fox__message">{displayMessage}</p> : null}
    </div>
  );
}
