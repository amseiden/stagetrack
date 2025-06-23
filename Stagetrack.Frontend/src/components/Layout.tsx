import React, { useState } from 'react'
import { NavLink, useLocation } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'
import { useTheme } from '../contexts/ThemeContext'
import { 
  LayoutDashboard, 
  FolderOpen, 
  CheckSquare, 
  Package, 
  ShoppingCart, 
  BarChart3, 
  Menu, 
  X, 
  LogOut,
  User
} from 'lucide-react'

interface LayoutProps {
  children: React.ReactNode
}

const Layout: React.FC<LayoutProps> = ({ children }) => {
  const [sidebarOpen, setSidebarOpen] = useState(false)
  const { user, logout } = useAuth()
  const { themeMode, themeStyle, toggleThemeMode, toggleThemeStyle } = useTheme()
  const location = useLocation()

  const navigation = [
    { name: 'Dashboard', href: '/', icon: LayoutDashboard },
    { name: 'Projects', href: '/projects', icon: FolderOpen },
    { name: 'Tasks', href: '/tasks', icon: CheckSquare },
    { name: 'Inventory', href: '/inventory', icon: Package },
    { name: 'Orders', href: '/orders', icon: ShoppingCart },
    { name: 'Reports', href: '/reports', icon: BarChart3 },
  ]

  return (
    <div className="min-h-screen bg-background-light dark:bg-background-dark flex transition-colors duration-300">
      {/* Sidebar */}
      <aside className={`fixed z-40 inset-y-0 left-0 w-60 bg-white dark:bg-primary-700 dark:text-neutral-50 shadow-lg flex flex-col transition-transform duration-300 lg:static lg:translate-x-0 ${sidebarOpen ? 'translate-x-0' : '-translate-x-full lg:translate-x-0'}`}>
        <div className="flex items-center justify-between h-16 px-6 border-b border-gray-200 dark:border-neutral-700">
          <h1 className="text-xl font-bold text-gray-900 dark:text-neutral-50">Stagetrack WMS</h1>
          <button
            onClick={() => setSidebarOpen(false)}
            className="lg:hidden p-1 rounded-md text-gray-400 hover:text-gray-600 dark:hover:text-neutral-200"
          >
            <X size={20} />
          </button>
        </div>
        <nav className="flex-1 overflow-y-auto px-3 py-4">
          <ul className="flex flex-col gap-y-1">
            {navigation.map((item) => {
              const Icon = item.icon
              return (
                <li key={item.name}>
                  <NavLink
                    to={item.href}
                    className={({ isActive }) =>
                      `flex items-center gap-3 px-3 py-2 rounded-md text-sm font-medium transition-colors
                      ${isActive ? 'bg-accent/10 text-accent dark:bg-accent/20 dark:text-accent' : 'text-gray-600 dark:text-neutral-200 hover:bg-gray-100 dark:hover:bg-primary-600 hover:text-gray-900 dark:hover:text-white'}`
                    }
                    onClick={() => setSidebarOpen(false)}
                  >
                    <Icon size={20} className="shrink-0" />
                    <span>{item.name}</span>
                  </NavLink>
                </li>
              )
            })}
          </ul>
        </nav>
        {/* User info and logout */}
        <div className="p-4 border-t border-gray-200 dark:border-neutral-700 mt-auto">
          <div className="flex items-center mb-3">
            <User size={20} className="text-gray-400 dark:text-neutral-300 mr-3" />
            <div className="flex-1 min-w-0">
              <p className="text-sm font-medium text-gray-900 dark:text-neutral-50 truncate">
                {user?.username}
              </p>
              <p className="text-xs text-gray-500 dark:text-neutral-300 truncate">
                {user?.role}
              </p>
            </div>
          </div>
          <button
            onClick={logout}
            className="w-full flex items-center px-3 py-2 text-sm font-medium text-gray-600 dark:text-neutral-200 hover:bg-gray-100 dark:hover:bg-primary-600 hover:text-gray-900 dark:hover:text-white rounded-md transition-colors"
          >
            <LogOut size={20} className="mr-3 text-gray-400 dark:text-neutral-300" />
            Logout
          </button>
        </div>
      </aside>

      {/* Main content */}
      <div className="flex-1 flex flex-col min-h-screen">
        {/* Top bar */}
        <header className="sticky top-0 z-10 bg-white dark:bg-primary-700 shadow-sm border-b border-gray-200 dark:border-neutral-700 h-16 flex items-center px-4 sm:px-6 lg:px-8">
          <button
            onClick={() => setSidebarOpen(true)}
            className="lg:hidden p-2 rounded-md text-gray-400 hover:text-gray-600 dark:hover:text-neutral-200 hover:bg-gray-100 dark:hover:bg-primary-600"
          >
            <Menu size={20} />
          </button>
          <div className="flex-1" />
          <span className="text-sm text-gray-500 dark:text-neutral-200 hidden sm:inline-block">
            Welcome, {user?.username}
          </span>
          {/* Style toggle */}
          <button
            onClick={toggleThemeStyle}
            className="ml-4 p-2 rounded-full border border-accent bg-white dark:bg-primary-700 dark:border-accent transition-colors hover:bg-accent/10 dark:hover:bg-accent/20 relative group"
            aria-label="Toggle Theme Style"
            tabIndex={0}
          >
            <span role="img" aria-label="Theme Style" className="text-xl">🎨</span>
            <span className="absolute left-1/2 -translate-x-1/2 mt-2 px-2 py-1 rounded bg-gray-800 text-white text-xs opacity-0 group-hover:opacity-100 pointer-events-none transition-opacity whitespace-nowrap z-50">
              Toggle Theme Style
            </span>
          </button>
          {/* Dark mode toggle */}
          <button
            onClick={toggleThemeMode}
            className="ml-2 p-2 rounded-full border border-accent bg-white dark:bg-primary-700 dark:border-accent transition-colors hover:bg-accent/10 dark:hover:bg-accent/20"
            aria-label="Toggle dark mode"
          >
            {themeMode === 'dark' ? (
              <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5 text-accent" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 12.79A9 9 0 1111.21 3a7 7 0 109.79 9.79z" /></svg>
            ) : (
              <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5 text-accent" fill="none" viewBox="0 0 24 24" stroke="currentColor"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 3v1m0 16v1m8.66-13.66l-.71.71M4.05 19.07l-.71.71M21 12h-1M4 12H3m16.66 6.66l-.71-.71M4.05 4.93l-.71-.71" /></svg>
            )}
          </button>
        </header>
        {/* Page content */}
        <main className="flex-1 w-full max-w-7xl mx-auto p-6 sm:p-8 transition-colors duration-300">
          {children}
        </main>
      </div>
    </div>
  )
}

export default Layout 