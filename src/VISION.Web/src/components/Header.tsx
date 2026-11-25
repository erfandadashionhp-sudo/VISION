import { useLanguage } from '../i18n/useLanguage'
import { LanguageSwitch } from './LanguageSwitch'
import { Icon } from './Icon'

interface HeaderProps {
  title: string
  mobileOpen: boolean
  onMobileMenuToggle: () => void
}

export function Header({ title, mobileOpen, onMobileMenuToggle }: HeaderProps) {
  const { t } = useLanguage()

  return (
    <header className="topbar">
      <div className="topbar-heading">
        <button
          type="button"
          className="mobile-menu-button"
          aria-label={mobileOpen ? t('closeNavigation') : t('openNavigation')}
          aria-expanded={mobileOpen}
          onClick={onMobileMenuToggle}
        >
          <Icon name={mobileOpen ? 'close' : 'menu'} />
        </button>
        <div className="header-title-group">
          <span className="header-overline">{t('brandName')}</span>
          <span className="header-title">{title}</span>
        </div>
      </div>
      <div className="topbar-actions">
        <span className="sample-data-pill"><span />{t('sampleData')}</span>
        <LanguageSwitch />
      </div>
    </header>
  )
}
