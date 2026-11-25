import { useState, type FormEvent } from 'react'
import { mockProfiles } from '../data/mockDrives'
import { useLanguage } from '../i18n/useLanguage'
import type { DriveCommunication } from '../types/drive'
import type { TranslationKey } from '../i18n/translations'
import { Icon } from '../components/Icon'

export interface RegistrationPreview {
  name: string
  identifier: string
  profileId: string
  factory: TranslationKey
  location: TranslationKey
  communication: DriveCommunication
  address: string
  port: number
  unitId: number
}

interface AddDrivePageProps {
  onOpenProfileLibrary: () => void
}

const factoryLocationOptions = [
  { factory: 'factoryWest', locations: ['locationWestPlant', 'locationWestLine3'] },
  { factory: 'factoryNorth', locations: ['locationNorthPlant', 'locationNorthMachineRoom'] },
  { factory: 'factoryEast', locations: ['locationEastPlant'] },
] as const

export function AddDrivePage({ onOpenProfileLibrary }: AddDrivePageProps) {
  const { t, locale } = useLanguage()
  const [name, setName] = useState('')
  const [identifier, setIdentifier] = useState('')
  const [profileId, setProfileId] = useState('')
  const [factory, setFactory] = useState<(typeof factoryLocationOptions)[number]['factory']>(factoryLocationOptions[0].factory)
  const [location, setLocation] = useState<(typeof factoryLocationOptions)[number]['locations'][number]>(factoryLocationOptions[0].locations[0])
  const [communication, setCommunication] = useState<DriveCommunication>('modbusTcp')
  const [address, setAddress] = useState('')
  const [port, setPort] = useState('502')
  const [unitId, setUnitId] = useState('1')
  const [preview, setPreview] = useState<RegistrationPreview | null>(null)
  const availableLocations = factoryLocationOptions.find((option) => option.factory === factory)?.locations ?? factoryLocationOptions[0].locations
  const selectedLocation = availableLocations.find((item) => item === location) ?? availableLocations[0]
  const selectedProfile = mockProfiles.find((profile) => profile.id === profileId)
  const sectionNumberFormat = new Intl.NumberFormat(locale === 'fa' ? 'fa-IR' : 'en-US', { minimumIntegerDigits: 2 })

  const submitPreview = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    const safeName = name.trim()
    const safeIdentifier = identifier.trim()
    if (!safeName || !safeIdentifier || !profileId || !address.trim()) return
    setPreview({
      name: safeName,
      identifier: safeIdentifier,
      profileId,
      factory,
      location: selectedLocation,
      communication,
      address: address.trim(),
      port: communication === 'modbusTcp' ? Number(port) : 0,
      unitId: Number(unitId),
    })
  }

  return (
    <div className="page-content add-drive-page">
      <div className="page-heading">
        <div>
          <p className="eyebrow">{t('addDrive')}</p>
          <h1>{t('addDriveTitle')}</h1>
          <p className="page-description">{t('addDriveDescription')}</p>
        </div>
        <span className="sample-note"><span />{t('previewOnly')}</span>
      </div>

      <form className="panel add-drive-form" onSubmit={submitPreview}>
        <section className="form-section">
          <div className="form-section-heading">
            <span className="form-section-index">{sectionNumberFormat.format(1)}</span>
            <div><h2>{t('driveIdentity')}</h2><p>{t('driveIdentityDescription')}</p></div>
          </div>
          <div className="form-grid">
            <label className="form-field">
              <span>{t('driveName')}</span>
              <input required value={name} onChange={(event) => setName(event.target.value)} placeholder={t('driveNamePlaceholder')} />
            </label>
            <label className="form-field">
              <span>{t('driveIdentifier')}</span>
              <input required value={identifier} onChange={(event) => setIdentifier(event.target.value)} placeholder={t('driveIdentifierPlaceholder')} />
            </label>
          </div>
        </section>

        <section className="form-section">
          <div className="form-section-heading">
            <span className="form-section-index">{sectionNumberFormat.format(2)}</span>
            <div><h2>{t('profileSelection')}</h2><p>{t('profileSelectionHint')}</p></div>
          </div>
          <label className="form-field">
            <span>{t('profileSelection')}</span>
            <select required value={profileId} onChange={(event) => setProfileId(event.target.value)}>
              <option value="">{t('selectProfile')}</option>
              {mockProfiles.map((profile) => <option value={profile.id} key={profile.id}>{t(profile.name)} · {t(profile.verification)}</option>)}
            </select>
          </label>
          {selectedProfile && (
            <div className="selected-profile-card">
              <span className="profile-icon"><Icon name="devices" size={18} /></span>
              <span><strong>{t(selectedProfile.name)}</strong><small>{t(selectedProfile.manufacturer)} · {t(selectedProfile.model)}</small></span>
              <span className="profile-unverified">{t(selectedProfile.verification)}</span>
            </div>
          )}
          <button type="button" className="text-action" onClick={onOpenProfileLibrary}>{t('manageProfiles')}<Icon name="chevron" size={15} /></button>
        </section>

        <section className="form-section">
          <div className="form-section-heading">
            <span className="form-section-index">{sectionNumberFormat.format(3)}</span>
            <div><h2>{t('installation')}</h2><p>{t('installationDescription')}</p></div>
          </div>
          <div className="form-grid">
            <label className="form-field">
              <span>{t('factory')}</span>
              <select value={factory} onChange={(event) => {
                const option = factoryLocationOptions.find((item) => item.factory === event.target.value)
                if (option) {
                  setFactory(option.factory)
                  setLocation(option.locations[0])
                }
              }}>
                {factoryLocationOptions.map((option) => <option value={option.factory} key={option.factory}>{t(option.factory)}</option>)}
              </select>
            </label>
            <label className="form-field">
              <span>{t('location')}</span>
              <select value={selectedLocation} onChange={(event) => {
                const nextLocation = availableLocations.find((item) => item === event.target.value)
                if (nextLocation) setLocation(nextLocation)
              }}>
                {availableLocations.map((option) => <option value={option} key={option}>{t(option)}</option>)}
              </select>
              <small className="field-note">{t('sampleLocationNote')}</small>
            </label>
          </div>
        </section>

        <section className="form-section">
          <div className="form-section-heading">
            <span className="form-section-index">{sectionNumberFormat.format(4)}</span>
            <div><h2>{t('communicationSetup')}</h2><p>{t('communicationSetupDescription')}</p></div>
          </div>
          <div className="form-grid">
            <label className="form-field">
              <span>{t('communicationType')}</span>
              <select value={communication} onChange={(event) => setCommunication(event.target.value as DriveCommunication)}>
                <option value="modbusTcp">{t('modbusTcp')}</option>
                <option value="modbusRtu">{t('modbusRtu')}</option>
              </select>
            </label>
            <label className="form-field">
              <span>{t(communication === 'modbusTcp' ? 'ipAddress' : 'serialPort')}</span>
              <input required value={address} onChange={(event) => setAddress(event.target.value)} placeholder={communication === 'modbusTcp' ? '192.0.2.10' : 'COM4'} />
            </label>
            {communication === 'modbusTcp' && (
              <label className="form-field">
                <span>{t('port')}</span>
                <input required type="number" min="1" max="65535" value={port} onChange={(event) => setPort(event.target.value)} />
              </label>
            )}
            <label className="form-field">
              <span>{t('unitId')}</span>
              <input required type="number" min="1" max="247" value={unitId} onChange={(event) => setUnitId(event.target.value)} />
            </label>
          </div>
        </section>

        <div className="form-footer">
          <span>{t('previewRegistrationNotice')}</span>
          <button type="submit" className="primary-button">{t('previewConfiguration')}<Icon name="chevron" size={16} /></button>
        </div>
      </form>

      {preview && (
        <section className="panel registration-preview" aria-live="polite">
          <div className="panel-heading">
            <div><h2>{t('previewRegistrationResult')}</h2><p className="panel-subtitle">{t('previewRegistrationNotice')}</p></div>
            <span className="future-label">{t('previewOnly')}</span>
          </div>
          <dl className="detail-list preview-detail-grid">
            <PreviewItem label={t('driveName')} value={preview.name} />
            <PreviewItem label={t('driveIdentifier')} value={preview.identifier} />
            <PreviewItem label={t('profileSelection')} value={t(mockProfiles.find((profile) => profile.id === preview.profileId)?.name ?? 'sampleProfileName')} />
            <PreviewItem label={t('factory')} value={t(preview.factory)} />
            <PreviewItem label={t('location')} value={t(preview.location)} />
            <PreviewItem label={t('communicationType')} value={t(preview.communication)} />
            <PreviewItem label={t('networkAddress')} value={preview.address} />
            {preview.communication === 'modbusTcp' && <PreviewItem label={t('port')} value={String(preview.port)} />}
            <PreviewItem label={t('unitId')} value={String(preview.unitId)} />
          </dl>
        </section>
      )}
    </div>
  )
}

function PreviewItem({ label, value }: { label: string; value: string }) {
  return <div className="detail-item"><dt>{label}</dt><dd>{value}</dd></div>
}
