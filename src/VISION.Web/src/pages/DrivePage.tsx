import type { DriveRecord, TrendLine } from '../types/drive'
import { useLanguage } from '../i18n/useLanguage'
import { CollapsiblePanel } from '../components/CollapsiblePanel'
import { TrendChart } from '../components/TrendChart'

export function DrivePage({ drive }: { drive: DriveRecord }) {
  const { t, locale } = useLanguage()
  const numberFormat = new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { maximumFractionDigits: 1 })
  const lastSeen = drive.lastSeenSeconds >= 60
    ? `${numberFormat.format(Math.floor(drive.lastSeenSeconds / 60))} ${t('unitMinutesAgo')}`
    : `${numberFormat.format(drive.lastSeenSeconds)} ${t('unitSecondsAgo')}`
  const trendLine: TrendLine = {
    id: drive.id,
    label: drive.name[locale],
    values: drive.speedTrend,
    color: 'var(--chart-primary)',
  }
  const communicationStatus = drive.status === 'offline'
    ? 'connectionOffline'
    : drive.status === 'warning'
      ? 'connectionWarning'
      : 'connectionOnline'

  return (
    <div className="page-content drive-page">
      <div className="page-heading drive-page-heading">
        <div>
          <p className="eyebrow">{t('drives')}</p>
          <h1>{drive.name[locale]}</h1>
          <div className="drive-heading-meta">
            <span className="identifier-chip">{drive.identifier}</span>
            <span className="drive-location-meta">{t(drive.factory)} · {t(drive.location)}</span>
          </div>
        </div>
        <div className="drive-heading-status">
          <span className="sample-note"><span />{t('sampleData')}</span>
          <span className={`status-pill status-${drive.status}`}><span />{t(drive.status)}</span>
        </div>
      </div>

      <div className="drive-panels">
        <CollapsiblePanel id={`${drive.id}-summary`} title={t('driveStatus')} description={t('driveDetails')} defaultOpen className="drive-panel-wide">
          <div className="drive-summary-grid">
            <DriveSummaryItem label={t('driveStatus')} value={t(drive.status)} tone={drive.status} />
            <DriveSummaryItem label={t('factory')} value={t(drive.factory)} />
            <DriveSummaryItem label={t('location')} value={t(drive.location)} />
            <DriveSummaryItem label={t('lastContact')} value={lastSeen} />
          </div>
        </CollapsiblePanel>

        <CollapsiblePanel id={`${drive.id}-parameters`} title={t('liveParameters')} description={t('sampleData')} defaultOpen className="drive-panel-wide">
          <div className="parameter-grid">
            {drive.parameters.map((parameter) => (
              <article className="parameter-card" key={parameter.key}>
                <span className="parameter-label">{t(parameter.key)}</span>
                <strong>{numberFormat.format(parameter.value)}<small>{parameter.unit}</small></strong>
                <span className={`quality-label quality-${parameter.quality}`}>
                  <span />{t(parameter.quality === 'good' ? 'goodQuality' : 'staleQuality')}
                </span>
              </article>
            ))}
          </div>
        </CollapsiblePanel>

        <CollapsiblePanel id={`${drive.id}-trend`} title={t('performanceTrend')} description={t('trendDescription')} defaultOpen className="drive-panel-wide trend-drive-panel">
          <TrendChart lines={[trendLine]} unit="RPM" label={`${t('performanceTrend')} · ${drive.name[locale]}`} />
        </CollapsiblePanel>

        <CollapsiblePanel id={`${drive.id}-information`} title={t('driveInformation')} description={t('selectedProfile')}>
          <dl className="detail-list">
            <DetailItem label={t('manufacturer')} value={t(drive.manufacturer)} />
            <DetailItem label={t('model')} value={t(drive.model)} />
            <DetailItem label={t('firmware')} value={t(drive.firmware)} />
            <DetailItem label={t('selectedProfile')} value={t(drive.profileName)} />
          </dl>
        </CollapsiblePanel>

        <CollapsiblePanel id={`${drive.id}-alarms`} title={t('errorsAndWarnings')} description={t('sampleData')}>
          {drive.alarmKeys.length === 0 ? (
            <p className="empty-panel-copy">{t('noDriveAlarms')}</p>
          ) : (
            <ul className="drive-alert-list">
              {drive.alarmKeys.map((alarm) => (
                <li key={alarm} className={drive.status === 'offline' ? 'alert-critical' : 'alert-warning'}>
                  <span className="alert-marker" />
                  <span>{t(alarm)}</span>
                </li>
              ))}
            </ul>
          )}
        </CollapsiblePanel>

        <CollapsiblePanel id={`${drive.id}-communications`} title={t('communications')} description={t('communicationStatus')} className="drive-panel-wide">
          <div className="communication-summary">
            <span className={`communication-state state-${drive.status}`} />
            <strong>{t(communicationStatus)}</strong>
            <span className="connection-protocol">{t(drive.communication)}</span>
          </div>
          <dl className="detail-list communication-details">
            <DetailItem label={t(drive.communication === 'modbusTcp' ? 'networkAddress' : 'serialPort')} value={drive.address} />
            {drive.communication === 'modbusTcp' && <DetailItem label={t('port')} value={numberFormat.format(drive.port)} />}
            {drive.communication === 'modbusRtu' && <DetailItem label={t('baudRate')} value={drive.address.split('·')[1]?.trim() ?? '—'} />}
            <DetailItem label={t('unitId')} value={numberFormat.format(drive.unitId)} />
            <DetailItem label={t('lastSuccessfulPoll')} value={drive.status === 'offline' ? lastSeen : t('lastUpdateJustNow')} />
          </dl>
        </CollapsiblePanel>
      </div>
    </div>
  )
}

function DriveSummaryItem({
  label,
  value,
  tone,
}: {
  label: string
  value: string
  tone?: DriveRecord['status']
}) {
  return (
    <div className="drive-summary-item">
      <span>{label}</span>
      {tone
        ? <strong className={`summary-status status-text status-${tone}`}><span className={`drive-state-dot state-${tone}`} />{value}</strong>
        : <strong>{value}</strong>}
    </div>
  )
}

function DetailItem({ label, value }: { label: string; value: string }) {
  return (
    <div className="detail-item">
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  )
}
