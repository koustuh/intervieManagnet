import React, { useState, useEffect } from 'react'
import { useAuth } from '../context/AuthContext'
import { useTranslation } from 'react-i18next'
import jobApplicationAPI from '../services/jobApplicationAPI'
import '../styles/dashboard.css'

const CandidateDashboard = () => {
  const { user } = useAuth()
  const { t } = useTranslation()
  const [applications, setApplications] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    const fetchApplications = async () => {
      try {
        setLoading(true)
        const response = await jobApplicationAPI.getCandidateApplications(user.id)
        setApplications(response.data)
      } catch (err) {
        setError(t('candidateDashboard.loading'))
        console.error(err)
      } finally {
        setLoading(false)
      }
    }

    if (user?.id) {
      fetchApplications()
    }
  }, [user])

  const getStatusColor = (status) => {
    const colors = {
      'Applied': '#007bff',
      'Shortlisted': '#17a2b8',
      'InterviewInProgress': '#ffc107',
      'OfferExtended': '#28a745',
      'Accepted': '#20c997',
      'Rejected': '#dc3545',
      'Declined': '#6c757d',
      'Withdrawn': '#e83e8c'
    }
    return colors[status] || '#6c757d'
  }

  return (
    <div className="dashboard-container">
      <div className="dashboard-header">
        <h1>{t('candidateDashboard.welcome')} {user?.firstName}!</h1>
        <p>{t('candidateDashboard.subtitle')}</p>
      </div>

      <div className="dashboard-grid">
        {/* Stats Cards */}
        <div className="stats-container">
          <div className="stat-card">
            <h3>{applications.length}</h3>
            <p>{t('candidateDashboard.totalApplications')}</p>
          </div>
          <div className="stat-card">
            <h3>{applications.filter(a => a.status === 'InterviewInProgress').length}</h3>
            <p>{t('candidateDashboard.inProgress')}</p>
          </div>
          <div className="stat-card">
            <h3>{applications.filter(a => a.status === 'OfferExtended').length}</h3>
            <p>{t('candidateDashboard.offers')}</p>
          </div>
          <div className="stat-card">
            <h3>{applications.filter(a => a.status === 'Rejected').length}</h3>
            <p>{t('candidateDashboard.rejected')}</p>
          </div>
        </div>

        {/* Applications List */}
        <div className="applications-section">
          <div className="section-header">
            <h2>{t('candidateDashboard.yourApplications')}</h2>
            <button className="btn-primary">{t('candidateDashboard.newApplication')}</button>
          </div>

          {error && <div className="error-message">{error}</div>}

          {loading ? (
            <div className="loading">{t('candidateDashboard.loading')}</div>
          ) : applications.length === 0 ? (
            <div className="empty-state">
              <p>{t('candidateDashboard.noApplications')}</p>
            </div>
          ) : (
            <div className="applications-list">
              {applications.map(app => (
                <div key={app.id} className="application-card">
                  <div className="card-header">
                    <h3>{app.jobTitle}</h3>
                    <span
                      className="status-badge"
                      style={{ backgroundColor: getStatusColor(app.status) }}
                    >
                      {t(`status.${app.status.charAt(0).toLowerCase() + app.status.slice(1)}`)}
                    </span>
                  </div>
                  <div className="card-body">
                    <p><strong>{t('applicationsPage.company')}:</strong> {app.company?.name}</p>
                    <p><strong>{t('applicationsPage.jobType')}:</strong> {app.jobType}</p>
                    <p><strong>{t('common.loading')}:</strong> {new Date(app.appliedDate).toLocaleDateString()}</p>
                    <p className="description">{app.jobDescription}</p>
                  </div>
                  <div className="card-footer">
                    <button className="btn-secondary">{t('common.viewDetails')}</button>
                    <button className="btn-secondary">{t('common.viewInterviews')}</button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  )
}

export default CandidateDashboard
