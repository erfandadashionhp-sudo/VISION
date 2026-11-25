import type { TranslationKey } from '../i18n/translations'

export type LocalizedText = Record<'en' | 'fa', string>
export type DriveStatus = 'online' | 'warning' | 'offline'
export type DriveCommunication = 'modbusTcp' | 'modbusRtu'

export interface DriveParameter {
  key: TranslationKey
  value: number
  unit: string
  quality: 'good' | 'stale'
}

export interface DriveRecord {
  id: string
  name: LocalizedText
  identifier: string
  status: DriveStatus
  factory: TranslationKey
  location: TranslationKey
  lastSeenSeconds: number
  profileName: TranslationKey
  manufacturer: TranslationKey
  model: TranslationKey
  firmware: TranslationKey
  communication: DriveCommunication
  address: string
  port: number
  unitId: number
  parameters: DriveParameter[]
  speedTrend: number[]
  alarmKeys: TranslationKey[]
}

export interface OverviewSignal {
  driveId: string
  parameter: TranslationKey
  value: number
  unit: string
}

export interface TrendLine {
  id: string
  label: string
  values: number[]
  color: string
}

export interface DriveProfile {
  id: string
  name: TranslationKey
  manufacturer: TranslationKey
  model: TranslationKey
  firmware: TranslationKey
  verification: TranslationKey
}
