import type { TranslationKey } from '../i18n/translations'

export type LogCategory = 'alarm' | 'communication' | 'system' | 'configuration'
export type LogSeverity = 'critical' | 'warning' | 'info'

export interface LogEntry {
  id: string
  timestamp: string
  driveId: string | null
  category: LogCategory
  severity: LogSeverity
  message: TranslationKey
}

export interface DriveLogEvent {
  id: string
  timestamp: string
  severity: 'warning' | 'critical'
  message: TranslationKey
}
