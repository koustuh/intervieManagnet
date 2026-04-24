import React, { useState } from 'react'
import { useAuth } from '../context/AuthContext'
import { useTranslation } from 'react-i18next'
import '../styles/dashboard.css'

const HRDashboard = () => {
  const { user } = useAuth()
  const { t } = useTranslation()
  const [activeTab, setActiveTab] = useState('interviews')

  return (
    <div className="dashboard-container">
      <div className="dashboard-header">
        <h1>{t('hrDashboard.title')}</h1>
        <p>{t('hrDashboard.subtitle')}</p>
      </div>

      <div className="dashboard-tabs">
        <button
          className={`tab-button ${activeTab === 'interviews' ? 'active' : ''}`}
          onClick={() => setActiveTab('interviews')}
        >
          {t('hrDashboard.upcomingInterviews')}
        </button>
        <button
          className={`tab-button ${activeTab === 'feedback' ? 'active' : ''}`}
          onClick={() => setActiveTab('feedback')}
        >
          {t('hrDashboard.candidateFeedback')}
        </button>
        <button
          className={`tab-button ${activeTab === 'schedule' ? 'active' : ''}`}
          onClick={() => setActiveTab('schedule')}
        >
          {t('hrDashboard.scheduleInterview')}
        </button>
      </div>

      <div className="tab-content">
        {activeTab === 'interviews' && (
          <div className="card">
            <h2>{t('hrDashboard.upcomingInterviews')}</h2>
            <p>{t('hrDashboard.comingSoon')}</p>
          </div>
        )}

        {activeTab === 'feedback' && (
          <div className="card">
            <h2>{t('hrDashboard.candidateFeedback')}</h2>
            <p>{t('hrDashboard.comingSoon')}</p>
          </div>
        )}

        {activeTab === 'schedule' && (
          <div className="card">
            <h2>{t('hrDashboard.scheduleInterview')}</h2>
            <p>{t('hrDashboard.comingSoon')}</p>
          </div>
        )}
      </div>
    </div>
  )
}

export default HRDashboard
