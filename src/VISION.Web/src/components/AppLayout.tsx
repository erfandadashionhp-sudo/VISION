import type { ReactNode } from 'react'
import { mockDrives } from '../data/mockDrives'
import type { DriveRecord } from '../types/drive'
import type { AppSection, MainSection } from '../types/navigation'
import { useLanguage } from '../i18n/useLanguage'
import { Header } from './Header'
import { Sidebar } from './Sidebar'

interface AppLayoutProps {
  children: ReactNode
  title: string
  activeSection: AppSection
  selectedDriveId: string | null
  collapsed: boolean
  mobileOpen: boolean
  driveMenuOpen: boolean
  onSelectSection: (section: MainSection) => void
  onToggleDriveMenu: () => void
  onSelectDrive: (drive: DriveRecord) => void
  onToggleCollapsed: () => void
  onMobileMenuToggle: () => void
}

export function AppLayout({
  children,
  title,
  activeSection,
  selectedDriveId,
  collapsed,
  mobileOpen,
  driveMenuOpen,
  onSelectSection,
  onToggleDriveMenu,
  onSelectDrive,
  onToggleCollapsed,
  onMobileMenuToggle,
}: AppLayoutProps) {
  const { t } = useLanguage()

  return (
    <div className={`app-shell ${collapsed ? 'is-collapsed' : ''}`}>
      <Sidebar
        activeSection={activeSection}
        selectedDriveId={selectedDriveId}
        collapsed={collapsed}
        mobileOpen={mobileOpen}
        driveMenuOpen={driveMenuOpen}
        onSelectSection={onSelectSection}
        onToggleDriveMenu={onToggleDriveMenu}
        onSelectDrive={(driveId) => {
          const drive = mockDrives.find((item) => item.id === driveId)
          if (drive) onSelectDrive(drive)
        }}
        onToggleCollapsed={onToggleCollapsed}
      />
      {mobileOpen && (
        <button
          type="button"
          className="sidebar-backdrop"
          aria-label={t('closeNavigation')}
          onClick={onMobileMenuToggle}
        />
      )}
      <div className="app-main">
        <Header title={title} mobileOpen={mobileOpen} onMobileMenuToggle={onMobileMenuToggle} />
        <main className="main-content">{children}</main>
      </div>
    </div>
  )
}
