import { useState, type ReactNode } from 'react';
import { NavLink, useLocation } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getAdminSystemHealth } from '@/entities/admin/api/adminApi';
import { AdminLanguageSwitcher } from '@/features/language-switcher/ui/AdminLanguageSwitcher';
import { AdminRoutePath, DatabaseHealthState } from '@/shared/config/enums';
import { useAdminI18n } from '@/shared/i18n/I18nContext';
import {
  AssessmentPaperIcon,
  CommunityForumIcon,
  DashboardGridIcon,
  DatabasePulseIcon,
  DictionaryBookIcon,
  LearningTopicIcon,
  MenuRailIcon,
  UsersShieldIcon,
} from '@/shared/ui/icons/AdminIcons';
import './AdminShell.css';

export function AdminShell({ children }: { children: ReactNode }) {
  const { messages } = useAdminI18n();
  const location = useLocation();
  const [menuOpen, setMenuOpen] = useState(false);

  const healthQuery = useQuery({
    queryKey: ['admin', 'health'],
    queryFn: ({ signal }) => getAdminSystemHealth(signal),
    retry: 1,
    staleTime: 30_000,
  });

  const navItems = [
    { path: AdminRoutePath.Dashboard, label: messages.navDashboard, icon: <DashboardGridIcon /> },
    { path: AdminRoutePath.Users, label: messages.navUsers, icon: <UsersShieldIcon /> },
    { path: AdminRoutePath.Dictionary, label: messages.navDictionary, icon: <DictionaryBookIcon /> },
    { path: AdminRoutePath.Learning, label: messages.navLearning, icon: <LearningTopicIcon /> },
    { path: AdminRoutePath.Assessments, label: messages.navAssessments, icon: <AssessmentPaperIcon /> },
    { path: AdminRoutePath.Community, label: messages.navCommunity, icon: <CommunityForumIcon /> },
  ];

  const activeNav = navItems.find((item) => item.path === location.pathname) ?? navItems[0];
  const isOnline = healthQuery.data?.state === DatabaseHealthState.Healthy;

  return (
    <div className="admin-shell">
      {menuOpen ? <div className="admin-overlay" onClick={() => setMenuOpen(false)} /> : null}

      <aside className={menuOpen ? 'admin-sidebar admin-sidebar--open' : 'admin-sidebar'}>
        <NavLink to={AdminRoutePath.Dashboard} className="admin-brand" onClick={() => setMenuOpen(false)}>
          <span className="admin-brand__mark">
            <img src="/LogoMark.png" alt="Kitsune" />
          </span>
          <span className="admin-brand__copy">
            <strong>{messages.brandTitle}</strong>
            <small>{messages.brandSubtitle}</small>
          </span>
        </NavLink>

        <nav className="admin-nav" aria-label="Admin navigation">
          {navItems.map((item) => (
            <NavLink
              key={item.path}
              to={item.path}
              end={item.path === AdminRoutePath.Dashboard}
              className={({ isActive }) => (isActive ? 'admin-nav__link admin-nav__link--active' : 'admin-nav__link')}
              onClick={() => setMenuOpen(false)}
            >
              <span className="admin-nav__icon">{item.icon}</span>
              <span>{item.label}</span>
            </NavLink>
          ))}
        </nav>
      </aside>

      <div className="admin-main">
        <header className="admin-topbar">
          <div className="admin-topbar__group">
            <button type="button" className="admin-menu-btn" aria-label="Menu" onClick={() => setMenuOpen((prev) => !prev)}>
              <MenuRailIcon />
            </button>
            <span className="admin-topbar__title">{activeNav.label}</span>
          </div>

          <div className="admin-topbar__group">
            <span className={isOnline ? 'admin-status-pill admin-status-pill--online' : 'admin-status-pill'}>
              <DatabasePulseIcon />
              <span>{isOnline ? messages.dbConnected : messages.dbDisconnected}</span>
            </span>
            <AdminLanguageSwitcher />
          </div>
        </header>

        <main className="admin-page">{children}</main>
      </div>
    </div>
  );
}
