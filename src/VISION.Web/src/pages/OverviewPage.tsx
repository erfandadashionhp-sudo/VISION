import { mockDrives, overviewSignals } from '../data/mockDrives'
import { useLanguage } from '../i18n/useLanguage'
import type { DriveRecord, TrendLine } from '../types/drive'
import { Icon } from '../components/Icon'
import { TrendChart } from '../components/TrendChart'

interface OverviewPageProps {
  onOpenDrive: (drive: DriveRecord) => void
}

function getStatusLabel(status: DriveRecord['status']) {
  return status
}

export function OverviewPage({ onOpenDrive }: OverviewPageProps) {
  const { t, locale } = useLanguage()
  const numberFormat = new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { maximumFractionDigits: 1 })
  const indexFormat = new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { minimumIntegerDigits: 2 })
  const onlineCount = mockDrives.filter((drive) => drive.status === 'online').length
  const alarmCount = mockDrives.reduce((total, drive) => total + drive.alarmKeys.length, 0)
  const trendLines: TrendLine[] = mockDrives.slice(0, 2).map((drive, index) => ({
    id: drive.id,
    label: drive.name[locale],
    values: drive.speedTrend,
    color: index === 0 ? 'var(--chart-primary)' : 'var(--chart-secondary)',
  }))

  return (
    <div className="page-content overview-page" id="overview">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{t('brandName')}</p>
          <h1>{t('pageOverview')}</h1>
          <p className="page-description">{t('pageOverviewDescription')}</p>
        </div>
        <span className="sample-note"><span />{t('sampleDataNotice')}</span>
      </div>

      <div className="overview-summary" aria-label={t('pageOverview')}>
        <SummaryValue label={t('registeredDrives')} value={numberFormat.format(mockDrives.length)} />
        <SummaryValue label={t('onlineDrives')} value={`${numberFormat.format(onlineCount)} / ${numberFormat.format(mockDrives.length)}`} tone="positive" />
        <SummaryValue label={t('activeAlarms')} value={numberFormat.format(alarmCount)} tone="attention" />
      </div>

      <div className="overview-main-grid">
        <section className="panel overview-chart-panel">
          <div className="panel-heading">
            <div>
              <h2>{t('performanceTrend')}</h2>
              <p className="panel-subtitle">{t('overviewTrendDescription')}</p>
            </div>
            <Icon name="trend" size={18} />
          </div>
          <TrendChart lines={trendLines} unit="RPM" label={t('overviewTrendDescription')} />
        </section>

        <section className="panel monitored-drives-panel">
          <div className="panel-heading">
            <div>
              <h2>{t('monitoredDrives')}</h2>
              <p className="panel-subtitle">{t('sampleData')}</p>
            </div>
            <Icon name="devices" size={18} />
          </div>
          <div className="monitored-drive-list">
            {mockDrives.map((drive) => (
              <button type="button" className="monitored-drive-row" key={drive.id} onClick={() => onOpenDrive(drive)}>
                <span className={`drive-state-dot state-${drive.status}`} />
                <span className="monitored-drive-copy">
                  <strong>{drive.name[locale]}</strong>
                  <small>{drive.identifier} · {t(drive.factory)}</small>
                </span>
                <span className={`status-text status-${drive.status}`}>{t(getStatusLabel(drive.status))}</span>
                <Icon name="chevron" size={15} />
              </button>
            ))}
          </div>
        </section>
      </div>

      <div className="overview-secondary-grid">
        <section className="panel signals-panel">
          <div className="panel-heading">
            <div>
              <h2>{t('selectedSignals')}</h2>
              <p className="panel-subtitle">{t('selectedSignalsDescription')}</p>
            </div>
          </div>
          <div className="signal-list">
            {overviewSignals.map((signal, index) => {
              const drive = mockDrives.find((item) => item.id === signal.driveId)
              if (!drive) return null
              return (
                <div className="signal-row" key={`${signal.driveId}-${signal.parameter}`}>
                  <span className="signal-index">{indexFormat.format(index + 1)}</span>
                  <span className="signal-name">
                    <strong>{t(signal.parameter)}</strong>
                    <small>{drive.name[locale]}</small>
                  </span>
                  <strong className="signal-value">{numberFormat.format(signal.value)} <small>{signal.unit}</small></strong>
                </div>
              )
            })}
          </div>
        </section>

        <section className="panel custom-dashboard-card">
          <span className="custom-dashboard-icon"><Icon name="add" size={18} /></span>
          <div>
            <h2>{t('designYourOverview')}</h2>
            <p>{t('designYourOverviewDescription')}</p>
          </div>
          <span className="future-label">{t('futureCapability')}</span>
        </section>
      </div>
    </div>
  )
}

function SummaryValue({ label, value, tone = 'default' }: { label: string; value: string; tone?: 'default' | 'positive' | 'attention' }) {
  return (
    <div className={`summary-value summary-${tone}`}>
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  )
}
