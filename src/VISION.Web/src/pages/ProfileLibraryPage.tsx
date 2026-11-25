import { mockProfiles } from '../data/mockDrives'
import { useLanguage } from '../i18n/useLanguage'
import { Icon } from '../components/Icon'

export function ProfileLibraryPage({ onBack }: { onBack: () => void }) {
  const { t } = useLanguage()

  return (
    <div className="page-content profile-library-page">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{t('addDrive')}</p>
          <h1>{t('profileLibrary')}</h1>
          <p className="page-description">{t('profileLibraryDescription')}</p>
        </div>
        <button type="button" className="quiet-button" onClick={onBack}><Icon name="chevron" size={16} />{t('backToAddDrive')}</button>
      </div>

      <div className="notice-card">
        <Icon name="alert" size={18} />
        <p>{t('profileLibraryBoundary')}</p>
      </div>

      <section className="panel profile-library-list">
        <div className="panel-heading">
          <div><h2>{t('availableProfiles')}</h2><p className="panel-subtitle">{t('previewOnly')}</p></div>
          <span className="future-label">{t('sampleData')}</span>
        </div>
        {mockProfiles.map((profile) => (
          <article className="profile-library-item" key={profile.id}>
            <span className="profile-icon"><Icon name="devices" size={18} /></span>
            <div className="profile-library-copy">
              <strong>{t(profile.name)}</strong>
              <span>{t(profile.manufacturer)} · {t(profile.model)}</span>
              <small>{t('profileCompatibility')}: {t(profile.firmware)}</small>
            </div>
            <span className="profile-unverified">{t(profile.verification)}</span>
          </article>
        ))}
        <div className="register-map-placeholder">
          <span className="register-map-icon"><Icon name="log" size={17} /></span>
          <div><strong>{t('registerMap')}</strong><span>{t('noVerifiedRegisters')}</span></div>
        </div>
        <p className="profile-library-footnote">{t('noProfileManagement')}</p>
      </section>
    </div>
  )
}
