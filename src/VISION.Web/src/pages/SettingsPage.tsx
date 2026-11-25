import { LanguageSwitch } from '../components/LanguageSwitch'
import { useLanguage } from '../i18n/useLanguage'
import type { IconName } from '../components/Icon'
import { Icon } from '../components/Icon'
import type { TranslationKey } from '../i18n/translations'

const settingCategories: { title: TranslationKey; description: TranslationKey; icon: IconName }[] = [
  { title: 'generalSettings', description: 'generalSettingsDescription', icon: 'settings' },
  { title: 'languageAppearance', description: 'languageAppearanceDescription', icon: 'overview' },
  { title: 'usersAccess', description: 'usersAccessDescription', icon: 'factory' },
  { title: 'communicationSettings', description: 'communicationSettingsDescription', icon: 'network' },
  { title: 'dataCollection', description: 'dataCollectionDescription', icon: 'pulse' },
  { title: 'backupRetention', description: 'backupRetentionDescription', icon: 'log' },
]

export function SettingsPage() {
  const { t, locale } = useLanguage()

  return (
    <div className="page-content settings-page">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{t('brandName')}</p>
          <h1>{t('settingsTitle')}</h1>
          <p className="page-description">{t('settingsDescription')}</p>
        </div>
      </div>

      <div className="settings-grid">
        {settingCategories.map((category) => (
          <section className="panel settings-card" key={category.title}>
            <span className="settings-icon"><Icon name={category.icon} size={19} /></span>
            <div className="settings-card-heading">
              <h2>{t(category.title)}</h2>
              <p>{t(category.description)}</p>
            </div>
            {category.title === 'languageAppearance' ? (
              <div className="setting-language-row">
                <span><small>{t('currentLanguage')}</small><strong>{t(locale === 'fa' ? 'persian' : 'english')}</strong></span>
                <LanguageSwitch />
              </div>
            ) : (
              <span className="future-label">{t('previewOnly')}</span>
            )}
          </section>
        ))}
      </div>
    </div>
  )
}
