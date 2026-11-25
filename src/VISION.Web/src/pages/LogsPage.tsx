import { useMemo, useState, type FormEvent } from 'react'
import { mockDrives } from '../data/mockDrives'
import { mockLogs } from '../data/mockLogs'
import { useLanguage } from '../i18n/useLanguage'
import type { LogCategory, LogEntry } from '../types/log'
import { Icon } from '../components/Icon'

const categories: LogCategory[] = ['alarm', 'communication', 'system', 'configuration']
const categoryCaptureKey: Record<LogCategory, 'captureAlarms' | 'captureCommunication' | 'captureSystem' | 'captureConfiguration'> = {
  alarm: 'captureAlarms',
  communication: 'captureCommunication',
  system: 'captureSystem',
  configuration: 'captureConfiguration',
}

export function LogsPage() {
  const { t, locale } = useLanguage()
  const [query, setQuery] = useState('')
  const [category, setCategory] = useState('')
  const [driveId, setDriveId] = useState('')
  const [fromDate, setFromDate] = useState('')
  const [toDate, setToDate] = useState('')
  const [customName, setCustomName] = useState('')
  const [creatingView, setCreatingView] = useState(false)
  const [customViews, setCustomViews] = useState<string[]>([])
  const [enabledCategories, setEnabledCategories] = useState<Record<LogCategory, boolean>>({
    alarm: true,
    communication: true,
    system: true,
    configuration: true,
  })

  const filteredLogs = useMemo(() => mockLogs.filter((log) => {
    const message = t(log.message).toLocaleLowerCase(locale)
    const drive = log.driveId ? mockDrives.find((item) => item.id === log.driveId) : undefined
    const driveName = drive ? `${drive.name[locale]} ${drive.identifier}`.toLocaleLowerCase(locale) : t('systemCategory').toLocaleLowerCase(locale)
    const matchesText = !query || `${message} ${driveName}`.includes(query.toLocaleLowerCase(locale))
    const logDay = log.timestamp.slice(0, 10)
    return matchesText
      && (!category || log.category === category)
      && (!driveId || log.driveId === driveId)
      && (!fromDate || logDay >= fromDate)
      && (!toDate || logDay <= toDate)
  }), [category, driveId, fromDate, locale, query, t, toDate])

  const submitCustomView = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const name = customName.trim()
    if (!name) return
    setCustomViews((views) => [...views, name])
    setCustomName('')
    setCreatingView(false)
  }

  return (
    <div className="page-content logs-page">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{t('logs')}</p>
          <h1>{t('logsTitle')}</h1>
          <p className="page-description">{t('logsDescription')}</p>
        </div>
        <span className="sample-note"><span />{t('sampleData')}</span>
      </div>

      <section className="panel logs-panel">
        <div className="logs-toolbar">
          <label className="search-field">
            <Icon name="search" size={17} />
            <span className="visually-hidden">{t('searchLogs')}</span>
            <input type="search" value={query} onChange={(event) => setQuery(event.target.value)} placeholder={t('searchLogs')} />
          </label>
          <label className="filter-field">
            <span>{t('filterCategory')}</span>
            <select value={category} onChange={(event) => setCategory(event.target.value)}>
              <option value="">{t('allCategories')}</option>
              {categories.map((item) => <option value={item} key={item}>{t(`${item}Category`)}</option>)}
            </select>
          </label>
          <label className="filter-field">
            <span>{t('filterDrive')}</span>
            <select value={driveId} onChange={(event) => setDriveId(event.target.value)}>
              <option value="">{t('allDrives')}</option>
              {mockDrives.map((drive) => <option value={drive.id} key={drive.id}>{drive.name[locale]}</option>)}
            </select>
          </label>
          <label className="filter-field date-filter">
            <span>{t('fromDate')}</span>
            <input type="date" value={fromDate} onChange={(event) => setFromDate(event.target.value)} />
          </label>
          <label className="filter-field date-filter">
            <span>{t('toDate')}</span>
            <input type="date" value={toDate} onChange={(event) => setToDate(event.target.value)} />
          </label>
        </div>

        <div className="log-table-wrap">
          <table className="log-table">
            <thead>
              <tr>
                <th>{t('severity')}</th>
                <th>{t('timestamp')}</th>
                <th>{t('source')}</th>
                <th>{t('category')}</th>
                <th>{t('event')}</th>
              </tr>
            </thead>
            <tbody>
              {filteredLogs.map((log) => <LogRow key={log.id} log={log} />)}
              {filteredLogs.length === 0 && (
                <tr><td className="empty-table-cell" colSpan={5}>{t('noMatchingLogs')}</td></tr>
              )}
            </tbody>
          </table>
        </div>
        <div className="log-table-footer">{new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US').format(filteredLogs.length)} {t('mockLogsCount')}</div>
      </section>

      <div className="logs-secondary-grid">
        <section className="panel log-preferences">
          <div className="panel-heading">
            <div>
              <h2>{t('logSettings')}</h2>
              <p className="panel-subtitle">{t('logSettingsDescription')}</p>
            </div>
            <span className="future-label">{t('previewOnly')}</span>
          </div>
          <div className="preference-list">
            {categories.map((item) => (
              <label className="preference-row" key={item}>
                <span>{t(categoryCaptureKey[item])}</span>
                <input type="checkbox" checked={enabledCategories[item]} onChange={() => setEnabledCategories((state) => ({ ...state, [item]: !state[item] }))} />
              </label>
            ))}
          </div>
        </section>

        <section className="panel custom-log-panel">
          <div className="panel-heading">
            <div>
              <h2>{t('customLogs')}</h2>
              <p className="panel-subtitle">{t('customLogsDescription')}</p>
            </div>
            {!creatingView && <button className="quiet-button" type="button" onClick={() => setCreatingView(true)}><Icon name="add" size={16} />{t('createCustomLog')}</button>}
          </div>
          {creatingView && (
            <form className="custom-log-form" onSubmit={submitCustomView}>
              <label className="form-field">
                <span>{t('customLogName')}</span>
                <input autoFocus required value={customName} onChange={(event) => setCustomName(event.target.value)} placeholder={t('customLogNamePlaceholder')} />
              </label>
              <div className="form-actions">
                <button className="primary-button" type="submit">{t('saveCustomLog')}</button>
                <button className="quiet-button" type="button" onClick={() => setCreatingView(false)}>{t('cancel')}</button>
              </div>
            </form>
          )}
          {customViews.length > 0
            ? <ul className="custom-view-list">{customViews.map((view, index) => <li key={`${view}-${index}`}>{view}<span>{t('previewOnly')}</span></li>)}</ul>
            : !creatingView && <p className="empty-panel-copy">{t('noCustomLogs')}</p>}
        </section>
      </div>
    </div>
  )

  function LogRow({ log }: { log: LogEntry }) {
    const drive = log.driveId ? mockDrives.find((item) => item.id === log.driveId) : undefined
    const date = new Intl.DateTimeFormat(locale === 'fa' ? 'fa-IR' : 'en-US', {
      dateStyle: 'medium',
      timeStyle: 'short',
    }).format(new Date(log.timestamp))
    return (
      <tr>
        <td><span className={`severity-badge severity-${log.severity}`}><span />{t(log.severity)}</span></td>
        <td className="log-time">{date}</td>
        <td>{drive ? <span className="log-source">{drive.name[locale]}<small>{drive.identifier}</small></span> : t('systemCategory')}</td>
        <td>{t(`${log.category}Category`)}</td>
        <td>{t(log.message)}</td>
      </tr>
    )
  }
}
