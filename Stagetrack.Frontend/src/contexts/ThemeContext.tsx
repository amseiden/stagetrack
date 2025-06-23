import React, { createContext, useContext, useEffect, useState } from 'react'

export type ThemeMode = 'light' | 'dark'
export type ThemeStyle = 'classic' | 'japanese'

interface ThemeContextType {
  themeMode: ThemeMode
  themeStyle: ThemeStyle
  toggleThemeMode: () => void
  toggleThemeStyle: () => void
  setThemeMode: (mode: ThemeMode) => void
  setThemeStyle: (style: ThemeStyle) => void
}

const ThemeContext = createContext<ThemeContextType | undefined>(undefined)

export const useTheme = () => {
  const ctx = useContext(ThemeContext)
  if (!ctx) throw new Error('useTheme must be used within ThemeProvider')
  return ctx
}

export const ThemeProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [themeMode, setThemeModeState] = useState<ThemeMode>(() => {
    if (typeof window !== 'undefined') {
      return (localStorage.getItem('themeMode') as ThemeMode) || 'light'
    }
    return 'light'
  })
  const [themeStyle, setThemeStyleState] = useState<ThemeStyle>(() => {
    if (typeof window !== 'undefined') {
      return (localStorage.getItem('themeStyle') as ThemeStyle) || 'japanese'
    }
    return 'japanese'
  })

  useEffect(() => {
    localStorage.setItem('themeMode', themeMode)
    if (themeMode === 'dark') {
      document.documentElement.classList.add('dark')
    } else {
      document.documentElement.classList.remove('dark')
    }
  }, [themeMode])

  useEffect(() => {
    localStorage.setItem('themeStyle', themeStyle)
    document.documentElement.classList.remove('theme-classic', 'theme-japanese')
    document.documentElement.classList.add(`theme-${themeStyle}`)
  }, [themeStyle])

  const setThemeMode = (mode: ThemeMode) => setThemeModeState(mode)
  const setThemeStyle = (style: ThemeStyle) => setThemeStyleState(style)
  const toggleThemeMode = () => setThemeModeState((m) => (m === 'light' ? 'dark' : 'light'))
  const toggleThemeStyle = () => setThemeStyleState((s) => (s === 'classic' ? 'japanese' : 'classic'))

  return (
    <ThemeContext.Provider value={{ themeMode, themeStyle, toggleThemeMode, toggleThemeStyle, setThemeMode, setThemeStyle }}>
      {children}
    </ThemeContext.Provider>
  )
} 