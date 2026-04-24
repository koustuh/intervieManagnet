import React, { useState } from 'react'
import { useAuth } from '../context/AuthContext'
import { useTranslation } from 'react-i18next'
import '../styles/dashboard.css'

const AdminDashboard = () => {
  const { user } = useAuth()
  const { t } = useTranslation()
  const [activeTab, setActiveTab] = useState('users')

  return (
    <div className="dashboard-container">
      <div className="dashboard-header">
        <h1>{t('adminDashboard.title')}</h1>
        <p>{t('adminDashboard.subtitle')}</p>
      </div>

      <div className="dashboard-tabs">
        <button
          className={`tab-button ${activeTab === 'users' ? 'active' : ''}`}
          onClick={() => setActiveTab('users')}
        >
          {t('adminDashboard.users')}
        </button>
        <button
          className={`tab-button ${activeTab === 'companies' ? 'active' : ''}`}
          onClick={() => setActiveTab('companies')}
        >
          {t('adminDashboard.companies')}
        </button>
        {user?.role === 'SuperAdmin' && (
          <button
            className={`tab-button ${activeTab === 'audit' ? 'active' : ''}`}
            onClick={() => setActiveTab('audit')}
          >
            {t('adminDashboard.auditLogs')}
          </button>
        )}
      </div>

      <div className="tab-content">
        {activeTab === 'users' && (
          <div className="card">
            <h2>{t('adminDashboard.userManagement')}</h2>
            <p>{t('adminDashboard.comingSoon')}</p>
          </div>
        )}

        {activeTab === 'companies' && (
          <div className="card">
            <h2>{t('adminDashboard.companyManagement')}</h2>
            <p>{t('adminDashboard.comingSoon')}</p>
          </div>
        )}

        {activeTab === 'audit' && user?.role === 'SuperAdmin' && (
          <div className="card">
            <h2>{t('adminDashboard.auditLogs')}</h2>
            <p>{t('adminDashboard.auditLogViewing')}</p>
          </div>
        )}
      </div>
    </div>
  )
}

export default AdminDashboard
