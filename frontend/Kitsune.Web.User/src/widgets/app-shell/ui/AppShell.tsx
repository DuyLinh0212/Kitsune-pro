import { useState, type ReactNode } from 'react';
import { NavLink, useLocation } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getSystemHealthStatus } from '@/entities/kitsune/api/kitsuneApi';
import { LanguageSwitcher } from '@/features/language-switcher/ui/LanguageSwitcher';
import { DatabaseHealthState, UserRoutePath } from '@/shared/config/enums';
import { useI18n } from '@/shared/i18n/I18nContext';
import {
  AssessmentCheckIcon,
  CommunitySparkIcon,
  DatabasePulseIcon,
  DictionaryBookIcon,
  HomeToriiIcon,
  LearningScrollIcon,
  MenuRailIcon,
} from '@/shared/ui/icons/KitsuneIcons';
import './AppShell.css';

interface AppShellProps {
  children: ReactNode;
}

export function AppShell({ children }: AppShellProps) {
  const { messages } = useI18n();
  const location = useLocation();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const healthQuery = useQuery({
    queryKey: ['system', 'health'],
    queryFn: ({ signal }) => getSystemHealthStatus(signal),
    retry: 1,
    staleTime: 30_000,
  });

  const navigationItems = [
    { path: UserRoutePath.Home, label: messages.navOverview, icon: <HomeToriiIcon size={18} /> },
    { path: UserRoutePath.Dictionary, label: messages.navDictionary, icon: <DictionaryBookIcon size={18} /> },
    { path: UserRoutePath.Learning, label: messages.navLearning, icon: <LearningScrollIcon size={18} /> },
    { path: UserRoutePath.Assessments, label: messages.navAssessments, icon: <AssessmentCheckIcon size={18} /> },
    { path: UserRoutePath.Community, label: messages.navCommunity, icon: <CommunitySparkIcon size={18} /> },
  ];

  const activeNav = navigationItems.find((item) => item.path === location.pathname) ?? navigationItems[0];
  const isDatabaseOnline = healthQuery.data?.state === DatabaseHealthState.Healthy;

  return (
    <div className="kitsune-shell">
      {mobileMenuOpen ? <div className="kitsune-overlay" onClick={() => setMobileMenuOpen(false)} /> : null}

      <aside className={mobileMenuOpen ? 'kitsune-sidebar kitsune-sidebar--open' : 'kitsune-sidebar'}>
        <NavLink to={UserRoutePath.Home} className="kitsune-brand" onClick={() => setMobileMenuOpen(false)}>
          <span className="kitsune-brand__mark">
            <img src="/LogoMark.png" alt="Kitsune" />
          </span>
          <span className="kitsune-brand__copy">
            <strong>{messages.brandTitle}</strong>
            <small>{messages.brandSubtitle}</small>
          </span>
        </NavLink>

        <nav className="kitsune-nav" aria-label="Primary">
          {navigationItems.map((item) => (
            <NavLink
              key={item.path}
              to={item.path}
              end={item.path === UserRoutePath.Home}
              className={({ isActive }) =>
                isActive ? 'kitsune-nav__link kitsune-nav__link--active' : 'kitsune-nav__link'
              }
              onClick={() => setMobileMenuOpen(false)}
            >
              <span className="kitsune-nav__icon">{item.icon}</span>
              <span>{item.label}</span>
            </NavLink>
          ))}
        </nav>

        <div className="kitsune-sidebar-footer">
          <DatabasePulseIcon size={16} />
          <span>{isDatabaseOnline ? messages.connectionOnline : messages.connectionOffline}</span>
        </div>
      </aside>

      <div className="kitsune-main">
        <header className="kitsune-topbar">
          <div className="kitsune-topbar__left">
            <button
              type="button"
              className="kitsune-menu-btn"
              aria-label="Menu"
              onClick={() => setMobileMenuOpen((prev) => !prev)}
            >
              <MenuRailIcon size={19} />
            </button>
            <span className="kitsune-topbar__title">{activeNav.label}</span>
          </div>

          <div className="kitsune-topbar__right">
            <span className={isDatabaseOnline ? 'kitsune-status-pill kitsune-status-pill--online' : 'kitsune-status-pill'}>
              <DatabasePulseIcon size={14} />
              <span>{isDatabaseOnline ? messages.connectionOnline : messages.connectionOffline}</span>
            </span>
            <LanguageSwitcher />
          </div>
        </header>

        <main className="kitsune-page">{children}</main>
      </div>
    </div>
  );
}
