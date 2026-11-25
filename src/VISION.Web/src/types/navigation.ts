export type AppSection = 'overview' | 'drive' | 'logs' | 'add-drive' | 'profile-library' | 'settings'
export type MainSection = Exclude<AppSection, 'drive' | 'profile-library'>
