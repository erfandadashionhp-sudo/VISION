export type IconName =
  | 'overview'
  | 'factory'
  | 'location'
  | 'devices'
  | 'equipment'
  | 'alarms'
  | 'reports'
  | 'settings'
  | 'menu'
  | 'close'
  | 'bell'
  | 'chevron'
  | 'pulse'
  | 'wifiOff'
  | 'arrowUp'
  | 'clock'
  | 'speed'
  | 'frequency'
  | 'current'
  | 'voltage'
  | 'temperature'
  | 'trend'
  | 'log'
  | 'add'
  | 'chevronDown'
  | 'collapse'
  | 'search'
  | 'network'
  | 'check'
  | 'alert'

const iconPaths: Record<IconName, string> = {
  overview: 'M3 3h7v7H3z M14 3h7v4h-7z M14 10h7v11h-7z M3 14h7v7H3z',
  factory: 'M3 21V8l6 3V8l6 3V4h6v17z M7 16h2 M12 16h2 M17 16h2',
  location: 'M20 10c0 5-8 11-8 11S4 15 4 10a8 8 0 1 1 16 0z M12 10a2.5 2.5 0 1 0 0-5 2.5 2.5 0 0 0 0 5z',
  devices: 'M5 4h14v16H5z M9 8h6 M9 12h6 M9 16h3',
  equipment: 'M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8z M19.4 15a1.7 1.7 0 0 0 .3 1.9l.1.1-1.6 2.8-.2-.1a1.7 1.7 0 0 0-1.9.3l-.1.1h-3.2l-.1-.2a1.7 1.7 0 0 0-1.6-1l-.2.1-2.8-1.6.1-.2a1.7 1.7 0 0 0-.3-1.9l-.1-.1v-3.2l.2-.1a1.7 1.7 0 0 0 1-1.6l-.1-.2 1.6-2.8.2.1a1.7 1.7 0 0 0 1.9-.3l.1-.1h3.2l.1.2a1.7 1.7 0 0 0 1.6 1l.2-.1 2.8 1.6-.1.2a1.7 1.7 0 0 0 .3 1.9l.1.1V15z',
  alarms: 'M18 9a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9 M10 21h4',
  reports: 'M4 19V5 M4 19h17 M7 15l4-4 3 2 6-7',
  settings: 'M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8z M19.4 15a1.7 1.7 0 0 0 .3 1.9l.1.1-1.6 2.8-.2-.1a1.7 1.7 0 0 0-1.9.3l-.1.1h-3.2l-.1-.2a1.7 1.7 0 0 0-1.6-1l-.2.1-2.8-1.6.1-.2a1.7 1.7 0 0 0-.3-1.9l-.1-.1v-3.2l.2-.1a1.7 1.7 0 0 0 1-1.6l-.1-.2 1.6-2.8.2.1a1.7 1.7 0 0 0 1.9-.3l.1-.1h3.2l.1.2a1.7 1.7 0 0 0 1.6 1l.2-.1 2.8 1.6-.1.2a1.7 1.7 0 0 0 .3 1.9l.1.1V15z',
  menu: 'M4 6h16 M4 12h16 M4 18h16',
  close: 'M6 6l12 12 M18 6 6 18',
  bell: 'M18 9a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9 M10 21h4',
  chevron: 'm9 18 6-6-6-6',
  pulse: 'M3 12h4l3-8 4 16 3-8h4',
  wifiOff: 'M2 8a16 16 0 0 1 20 0 M5 11a11 11 0 0 1 8-2 M8.5 14.5a5 5 0 0 1 3-.9 M3 3l18 18 M12 20h.01',
  arrowUp: 'M7 14l5-5 5 5 M12 9v11',
  clock: 'M12 8v4l3 2 M21 12a9 9 0 1 1-18 0 9 9 0 0 1 18 0z',
  speed: 'M4 18a9 9 0 1 1 16 0 M12 13l4-4 M7 18h10',
  frequency: 'M4 12h3l2-6 4 12 2-6h5',
  current: 'M4 12h4l2-7 4 14 2-7h4',
  voltage: 'm13 2-3 8h6l-5 12 1-9H7z',
  temperature: 'M14 14.8V5a3 3 0 0 0-6 0v9.8a5 5 0 1 0 6 0z M11 11v7',
  trend: 'M3 17l6-6 4 4 8-9 M15 6h6v6',
  log: 'M6 4h12v17H6z M9 8h6 M9 12h6 M9 16h4',
  add: 'M12 5v14 M5 12h14',
  chevronDown: 'm6 9 6 6 6-6',
  collapse: 'M10 5 3 12l7 7 M4 12h16',
  search: 'm20 20-4.5-4.5 M18 10.5a7.5 7.5 0 1 1-15 0 7.5 7.5 0 0 1 15 0z',
  network: 'M12 8v8 M8 12H5 M19 12h-3 M7 12a2 2 0 1 1-4 0 2 2 0 0 1 4 0z M17 12a2 2 0 1 1 4 0 2 2 0 0 1-4 0z M14 6a2 2 0 1 1-4 0 2 2 0 0 1 4 0z M14 18a2 2 0 1 1-4 0 2 2 0 0 1 4 0z',
  check: 'm5 12 4 4L19 6',
  alert: 'M12 9v4 M12 17h.01 M10.3 3.9 2.5 18a2 2 0 0 0 1.7 3h15.6a2 2 0 0 0 1.7-3l-7.8-14.1a2 2 0 0 0-3.4 0z',
}

export function Icon({ name, size = 20 }: { name: IconName; size?: number }) {
  return (
    <svg
      aria-hidden="true"
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.7"
      strokeLinecap="round"
      strokeLinejoin="round"
      focusable="false"
    >
      <path d={iconPaths[name]} />
    </svg>
  )
}
