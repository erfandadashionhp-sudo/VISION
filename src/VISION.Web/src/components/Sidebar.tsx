import { mockDrives } from '../data/mockDrives'
import type { DriveRecord } from '../types/drive'
import type { AppSection, MainSection } from '../types/navigation'
import { useLanguage } from '../i18n/useLanguage'
import { Icon, type IconName } from './Icon'

interface SidebarProps {
  activeSection: AppSection
  selectedDriveId: string | null
  collapsed: boolean
  mobileOpen: boolean
  driveMenuOpen: boolean
  onSelectSection: (section: MainSection) => void
  onToggleDriveMenu: () => void
  onSelectDrive: (driveId: string) => void
  onToggleCollapsed: () => void
}

const mainItems: { section: MainSection; label: 'overview' | 'logs' | 'addDrive' | 'settings'; icon: IconName }[] = [
  { section: 'overview', label: 'overview', icon: 'overview' },
  { section: 'logs', label: 'logs', icon: 'log' },
  { section: 'add-drive', label: 'addDrive', icon: 'add' },
  { section: 'settings', label: 'settings', icon: 'settings' },
]

function DriveMenuItem({
  drive,
  selected,
  onSelect,
}: {
  drive: DriveRecord
  selected: boolean
  onSelect: () => void
}) {
  const { locale, t } = useLanguage()

  return (
    <button
      type="button"
      className={selected ? 'drive-menu-item is-selected' : 'drive-menu-item'}
      aria-current={selected ? 'page' : undefined}
      onClick={onSelect}
      title={`${drive.name[locale]} · ${drive.identifier}`}
    >
      <span className={`drive-state-dot state-${drive.status}`} />
      <span className="drive-menu-copy">
        <strong>{drive.name[locale]}</strong>
        <small>{drive.identifier}</small>
      </span>
      <span className="drive-menu-status">{t(drive.status)}</span>
    </button>
  )
}

export function Sidebar({
  activeSection,
  selectedDriveId,
  collapsed,
  mobileOpen,
  driveMenuOpen,
  onSelectSection,
  onToggleDriveMenu,
  onSelectDrive,
  onToggleCollapsed,
}: SidebarProps) {
  const { locale, t } = useLanguage()
  const driveActive = activeSection === 'drive'
  const sidebarClasses = [
    'sidebar',
    collapsed ? 'is-collapsed' : '',
    mobileOpen ? 'is-mobile-open' : '',
  ].filter(Boolean).join(' ')

  return (
    <aside className={sidebarClasses}>
      <div className="sidebar-brand-row">
        <a className="brand" href="#overview" onClick={(event) => {
          event.preventDefault()
          onSelectSection('overview')
        }}>
          <span className="brand-mark" aria-hidden="true">
            <span />
            <span />
            <span />
          </span>
          <span className="brand-copy">
            <strong>{t('brandName')}</strong>
            <small>{t('brandSubtitle')}</small>
          </span>
        </a>
        <button
          type="button"
          className="sidebar-collapse-button"
          aria-label={collapsed ? t('expandSidebar') : t('collapseSidebar')}
          title={collapsed ? t('expandSidebar') : t('collapseSidebar')}
          onClick={onToggleCollapsed}
        >
          <Icon name="collapse" size={17} />
        </button>
      </div>

      <div className="sidebar-section-label">{t('navigation')}</div>
      <nav className="sidebar-nav" aria-label={t('navigation')}>
        {mainItems.slice(0, 1).map((item) => (
          <button
            type="button"
            key={item.section}
            className={activeSection === item.section ? 'nav-item is-active' : 'nav-item'}
            aria-label={t(item.label)}
            aria-current={activeSection === item.section ? 'page' : undefined}
            title={collapsed ? t(item.label) : undefined}
            onClick={() => onSelectSection(item.section)}
          >
            <Icon name={item.icon} size={19} />
            <span className="nav-label">{t(item.label)}</span>
          </button>
        ))}

        <div className={`drive-navigation ${driveActive ? 'is-active' : ''} ${driveMenuOpen ? 'is-expanded' : ''}`}>
          <button
            type="button"
            className={driveActive ? 'nav-item is-active' : 'nav-item'}
            aria-label={t('drives')}
            aria-expanded={driveMenuOpen}
            title={collapsed ? t('drives') : undefined}
            onClick={onToggleDriveMenu}
          >
            <Icon name="devices" size={19} />
            <span className="nav-label">{t('drives')}</span>
            <Icon name="chevronDown" size={15} />
          </button>
          {driveMenuOpen && (
            <div className={collapsed ? 'drive-submenu is-floating' : 'drive-submenu'}>
              <div className="drive-submenu-heading">
                <span>{t('registeredDrives')}</span>
                <span>{new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US').format(mockDrives.length)}</span>
              </div>
              {mockDrives.map((drive) => (
                <DriveMenuItem
                  key={drive.id}
                  drive={drive}
                  selected={selectedDriveId === drive.id}
                  onSelect={() => onSelectDrive(drive.id)}
                />
              ))}
            </div>
          )}
        </div>

        {mainItems.slice(1).map((item) => (
          <button
            type="button"
            key={item.section}
            className={activeSection === item.section || (item.section === 'add-drive' && activeSection === 'profile-library') ? 'nav-item is-active' : 'nav-item'}
            aria-label={t(item.label)}
            aria-current={activeSection === item.section || (item.section === 'add-drive' && activeSection === 'profile-library') ? 'page' : undefined}
            title={collapsed ? t(item.label) : undefined}
            onClick={() => onSelectSection(item.section)}
          >
            <Icon name={item.icon} size={19} />
            <span className="nav-label">{t(item.label)}</span>
          </button>
        ))}
      </nav>

      <div className="sidebar-bottom">
        <div className="sidebar-footer-mark"><span />{!collapsed && <span>{t('sampleData')}</span>}</div>
      </div>
    </aside>
  )
}
