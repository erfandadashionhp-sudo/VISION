import { useLanguage } from '../i18n/useLanguage'

export function LanguageSwitch() {
  const { locale, setLocale, t } = useLanguage()

  return (
    <div className="language-switch" role="group" aria-label={t('language')}>
      <button
        type="button"
        className={locale === 'en' ? 'language-option is-active' : 'language-option'}
        aria-label={t('switchToEnglish')}
        aria-pressed={locale === 'en'}
        onClick={() => setLocale('en')}
      >
        EN
      </button>
      <span className="language-divider" aria-hidden="true" />
      <button
        type="button"
        className={locale === 'fa' ? 'language-option is-active' : 'language-option'}
        aria-label={t('switchToPersian')}
        aria-pressed={locale === 'fa'}
        onClick={() => setLocale('fa')}
      >
        فا
      </button>
    </div>
  )
}
