import { Link as RouterLink, useLocation, useNavigate } from 'react-router-dom'
import { clearAuth, loadAuth } from '../features/auth/authStore'
import { useState } from 'react'
import {
  LayoutDashboard,
  Users,
  Car,
  CalendarCheck,
  LogOut,
  Wrench,
  Menu,
  X,
} from 'lucide-react'

const navItems = [
  { to: '/', label: 'Dashboard', icon: <LayoutDashboard /> },
  { to: '/customers', label: 'Customers', icon: <Users /> },
  { to: '/vehicles', label: 'Vehicles', icon: <Car /> },
  { to: '/bookings', label: 'Bookings', icon: <CalendarCheck /> },
]

export function AppShell(props: { children: React.ReactNode; pageTitle?: string }) {
  const navigate = useNavigate()
  const location = useLocation()
  const auth = loadAuth()
  const [sidebarOpen, setSidebarOpen] = useState(false)

  const logout = () => {
    clearAuth()
    navigate('/login', { replace: true })
  }

  const initials = (auth.username ?? 'U').slice(0, 2).toUpperCase()

  return (
    <div className="app-layout">
      {/* Mobile overlay */}
      {sidebarOpen && (
        <div className="sidebar-overlay visible" onClick={() => setSidebarOpen(false)} />
      )}

      {/* Sidebar */}
      <aside className={`sidebar${sidebarOpen ? ' open' : ''}`}>
        <RouterLink to="/" className="sidebar-brand" onClick={() => setSidebarOpen(false)}>
          <span className="sidebar-brand-icon">
            <Wrench />
          </span>
          <span>
            <span className="sidebar-brand-text">CarService</span>
            <span className="sidebar-brand-sub">ERP Platform</span>
          </span>
        </RouterLink>

        <nav className="sidebar-nav">
          <span className="sidebar-section-title">Main Menu</span>
          {navItems.map((item) => (
            <RouterLink
              key={item.to}
              to={item.to}
              className={`sidebar-link${location.pathname === item.to ? ' active' : ''}`}
              onClick={() => setSidebarOpen(false)}
            >
              {item.icon}
              {item.label}
            </RouterLink>
          ))}
        </nav>

        <div className="sidebar-footer">
          <div className="sidebar-user">
            <span className="sidebar-user-avatar">{initials}</span>
            <div className="sidebar-user-info">
              <div className="sidebar-user-name">{auth.username ?? 'User'}</div>
              <div className="sidebar-user-role">Administrator</div>
            </div>
            <button
              className="sidebar-logout-btn"
              onClick={logout}
              title="Logout"
            >
              <LogOut />
            </button>
          </div>
        </div>
      </aside>

      {/* Main */}
      <div className="main-content">
        <header className="topbar">
          <button
            className="mobile-menu-btn"
            onClick={() => setSidebarOpen(!sidebarOpen)}
            aria-label="Toggle menu"
          >
            {sidebarOpen ? <X /> : <Menu />}
          </button>
          <div className="topbar-breadcrumb">
            CarService <span style={{ color: 'var(--gray-300)' }}>/</span>{' '}
            <span>{props.pageTitle ?? 'Dashboard'}</span>
          </div>
        </header>

        <div className="page-content animate-in">
          {props.children}
        </div>
      </div>
    </div>
  )
}
