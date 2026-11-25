import type { LogEntry } from '../types/log'

export const mockLogs: LogEntry[] = [
  { id: 'event-01', timestamp: '2026-11-26T08:42:00', driveId: 'drive-cooling-01', category: 'alarm', severity: 'warning', message: 'alarmMotorTemp' },
  { id: 'event-02', timestamp: '2026-11-26T08:31:00', driveId: 'drive-transfer-03', category: 'communication', severity: 'critical', message: 'alarmCommLoss' },
  { id: 'event-03', timestamp: '2026-11-26T08:17:00', driveId: 'drive-compressor-02', category: 'alarm', severity: 'warning', message: 'alarmVibration' },
  { id: 'event-04', timestamp: '2026-11-26T07:56:00', driveId: null, category: 'system', severity: 'info', message: 'systemPollCycle' },
  { id: 'event-05', timestamp: '2026-11-26T07:44:00', driveId: 'drive-transfer-03', category: 'communication', severity: 'critical', message: 'alarmDriveOffline' },
  { id: 'event-06', timestamp: '2026-11-26T07:28:00', driveId: null, category: 'configuration', severity: 'info', message: 'systemSettingsChanged' },
]
