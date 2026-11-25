import { useState } from 'react'
import { mockDrives } from './data/mockDrives'
import { AppLayout } from './components/AppLayout'
import { useLanguage } from './i18n/useLanguage'
import { AddDrivePage } from './pages/AddDrivePage'
import { DrivePage } from './pages/DrivePage'
import { LogsPage } from './pages/LogsPage'
import { OverviewPage } from './pages/OverviewPage'
import { ProfileLibraryPage } from './pages/ProfileLibraryPage'
import { SettingsPage } from './pages/SettingsPage'
import type { AppSection, MainSection } from './types/navigation'
import type { DriveRecord } from './types/drive'
import './App.css'

function App() {
  const { locale, t } = useLanguage()
  const [activeSection, setActiveSection] = useState<AppSection>('overview')
  const [selectedDriveId, setSelectedDriveId] = useState<string | null>(null)
  const [collapsed, setCollapsed] = useState(() => window.localStorage.getItem('vision-sidebar-collapsed') === 'true')
  const [mobileOpen, setMobileOpen] = useState(false)
  const [driveMenuOpen, setDriveMenuOpen] = useState(false)
  const selectedDrive = mockDrives.find((drive) => drive.id === selectedDriveId) ?? null
  const title = activeSection === 'drive' && selectedDrive
    ? selectedDrive.name[locale]
    : activeSection === 'profile-library'
      ? t('profileLibrary')
      : t(sectionTitle(activeSection))

  const selectSection = (section: MainSection) => {
    setActiveSection(section)
    setDriveMenuOpen(false)
    if (section !== 'add-drive') setSelectedDriveId(null)
    setMobileOpen(false)
  }
  const selectDrive = (drive: DriveRecord) => {
    setSelectedDriveId(drive.id)
    setActiveSection('drive')
    setDriveMenuOpen(true)
    setMobileOpen(false)
  }
  const toggleCollapsed = () => {
    const next = !collapsed
    window.localStorage.setItem('vision-sidebar-collapsed', String(next))
    setCollapsed(next)
  }

  return (
    <AppLayout
      title={title}
      activeSection={activeSection}
      selectedDriveId={selectedDriveId}
      collapsed={collapsed}
      mobileOpen={mobileOpen}
      driveMenuOpen={driveMenuOpen}
      onSelectSection={selectSection}
      onToggleDriveMenu={() => setDriveMenuOpen((open) => !open)}
      onSelectDrive={selectDrive}
      onToggleCollapsed={toggleCollapsed}
      onMobileMenuToggle={() => setMobileOpen((open) => !open)}
    >
      {activeSection === 'overview' && <OverviewPage onOpenDrive={selectDrive} />}
      {activeSection === 'drive' && selectedDrive && <DrivePage drive={selectedDrive} />}
      {activeSection === 'logs' && <LogsPage />}
      {activeSection === 'add-drive' && <AddDrivePage onOpenProfileLibrary={() => setActiveSection('profile-library')} />}
      {activeSection === 'profile-library' && <ProfileLibraryPage onBack={() => setActiveSection('add-drive')} />}
      {activeSection === 'settings' && <SettingsPage />}
    </AppLayout>
  )
}

function sectionTitle(section: AppSection): 'pageOverview' | 'drives' | 'logsTitle' | 'addDriveTitle' | 'settingsTitle' | 'profileLibrary' {
  switch (section) {
    case 'overview': return 'pageOverview'
    case 'drive': return 'drives'
    case 'logs': return 'logsTitle'
    case 'add-drive': return 'addDriveTitle'
    case 'profile-library': return 'profileLibrary'
    case 'settings': return 'settingsTitle'
  }
}

export default App
