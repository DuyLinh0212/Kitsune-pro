import { useEffect, useState } from 'react';
import Lottie from 'lottie-react';
import { useAdminI18n } from '../../i18n/I18nContext';

interface LoadingFoxProps {
  message?: string;
  size?: number;
}

let cachedAnimationData: object | null = null;

export function LoadingFox({ message, size = 136 }: LoadingFoxProps) {
  const { messages } = useAdminI18n();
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

  return (
    <div className="admin-loading-fox" role="status" aria-live="polite">
      <div style={{ width: size, height: size }}>
        {animationData ? (
          <Lottie animationData={animationData} loop autoplay style={{ width: size, height: size }} />
        ) : (
          <img src="/LogoMark.png" alt="Kitsune" width={size} height={size} style={{ objectFit: 'contain' }} />
        )}
      </div>
      {displayMessage ? <p className="admin-loading-fox__message">{displayMessage}</p> : null}
    </div>
  );
}
