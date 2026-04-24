import React from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { useTranslation } from 'react-i18next'
import '../styles/layout.css'

const Layout = ({ children }) => {
  const { user, logout, isAuthenticated } = useAuth()
  const navigate = useNavigate()
  const { t, i18n } = useTranslation()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  const changeLanguage = (lng) => {
    i18n.changeLanguage(lng)
  }

  if (!isAuthenticated) {
    return children
  }

  const getNavItems = () => {
    const baseItems = [
      { label: t('nav.dashboard'), path: '/dashboard' }
    ]

    if (user?.role === 'Candidate') {
      return [
        ...baseItems,
        { label: t('nav.myApplications'), path: '/applications' },
        { label: t('nav.interviews'), path: '/interviews' },
        { label: t('nav.profile'), path: '/profile' }
      ]
    } else if (user?.role === 'HR') {
      return [
        ...baseItems,
        { label: t('nav.interviews'), path: '/interviews' },
        { label: t('nav.candidates'), path: '/candidates' },
        { label: t('nav.reports'), path: '/reports' }
      ]
    } else if (user?.role === 'Admin' || user?.role === 'SuperAdmin') {
      return [
        ...baseItems,
        { label: t('nav.users'), path: '/users' },
        { label: t('nav.companies'), path: '/companies' },
        { label: t('nav.reports'), path: '/reports' },
        ...(user?.role === 'SuperAdmin' ? [{ label: t('nav.audit'), path: '/audit' }] : [])
      ]
    }

    return baseItems
  }

  const navItems = getNavItems()

  return (
    <div className="layout">
      <nav className="navbar">
        <div className="navbar-container">
          <div className="navbar-brand">
            <h2>{t('brand.name')}</h2>
          </div>

          <ul className="navbar-menu">
            {navItems.map(item => (
              <li key={item.path}>
                <a href={item.path}>{item.label}</a>
              </li>
            ))}
          </ul>

          <div className="navbar-user">
            <div className="language-switcher">
              <button
                className={i18n.language === 'en' ? 'active' : ''}
                onClick={() => changeLanguage('en')}
              >
                EN
              </button>
              <button
                className={i18n.language === 'it' ? 'active' : ''}
                onClick={() => changeLanguage('it')}
              >
                IT
              </button>
            </div>
            <span className="user-info">
              {user?.firstName} {user?.lastName}
              <small>{user?.role}</small>
            </span>
            <button className="btn-logout" onClick={handleLogout}>
              {t('auth.logout')}
            </button>
          </div>
        </div>
      </nav>

      <main className="main-content">
        {children}
      </main>
    </div>
  )
}

export default Layout
