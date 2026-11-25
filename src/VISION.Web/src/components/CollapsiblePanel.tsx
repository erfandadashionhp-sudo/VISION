import { useState, type ReactNode } from 'react'
import { useLanguage } from '../i18n/useLanguage'
import { Icon } from './Icon'

interface CollapsiblePanelProps {
  id: string
  title: string
  description?: string
  defaultOpen?: boolean
  className?: string
  children: ReactNode
}

export function CollapsiblePanel({
  id,
  title,
  description,
  defaultOpen = false,
  className = '',
  children,
}: CollapsiblePanelProps) {
  const { t } = useLanguage()
  const storageKey = `vision-drive-panel:${id}`
  const [open, setOpen] = useState(() => {
    const saved = window.localStorage.getItem(storageKey)
    return saved === null ? defaultOpen : saved === 'open'
  })

  const toggle = () => {
    const next = !open
    window.localStorage.setItem(storageKey, next ? 'open' : 'closed')
    setOpen(next)
  }

  return (
    <section className={`collapsible-panel ${className}`}>
      <div className="collapsible-heading">
        <button
          type="button"
          className="panel-toggle"
          aria-expanded={open}
          aria-controls={`panel-content-${id}`}
          onClick={toggle}
        >
          <span className={open ? 'panel-chevron is-open' : 'panel-chevron'}>
            <Icon name="chevronDown" size={17} />
          </span>
          <span className="panel-heading-copy">
            <strong>{title}</strong>
            {description && <small>{description}</small>}
          </span>
        </button>
        <span className="panel-heading-meta">{open ? t('collapsePanel') : t('expandPanel')}</span>
      </div>
      <div className="collapsible-content" id={`panel-content-${id}`} hidden={!open}>{children}</div>
    </section>
  )
}
