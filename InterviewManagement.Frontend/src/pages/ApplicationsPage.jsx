import React, { useState, useEffect } from 'react'
import { useAuth } from '../context/AuthContext'
import { useTranslation } from 'react-i18next'
import jobApplicationAPI from '../services/jobApplicationAPI'
import companyAPI from '../services/companyAPI'
import '../styles/dashboard.css'

const ApplicationsPage = () => {
  const { user } = useAuth()
  const { t } = useTranslation()
  const [applications, setApplications] = useState([])
  const [companies, setCompanies] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)
  const [showForm, setShowForm] = useState(false)
  const [formData, setFormData] = useState({
    companyId: '',
    jobTitle: '',
    jobType: 1,
    jobDescription: ''
  })

  const jobTypes = [
    { value: 1, labelKey: 'jobType.fullTime' },
    { value: 2, labelKey: 'jobType.partTime' },
    { value: 3, labelKey: 'jobType.contract' },
    { value: 4, labelKey: 'jobType.internship' },
    { value: 5, labelKey: 'jobType.freelance' }
  ]

  const statusLabels = {
    'Applied': t('status.applied'),
    'Shortlisted': t('status.shortlisted'),
    'Rejected': t('status.rejected'),
    'InterviewInProgress': t('status.interviewInProgress'),
    'OfferExtended': t('status.offerExtended'),
    'Accepted': t('status.accepted'),
    'Declined': t('status.declined'),
    'Withdrawn': t('status.withdrawn')
  }

  const fetchApplications = async () => {
    try {
      setLoading(true)
      const candidateId = user?.candidateProfileId || user?.id
      if (!candidateId) {
        setError(t('applicationsPage.noApplications'))
        setLoading(false)
        return
      }
      const response = await jobApplicationAPI.getCandidateApplications(candidateId)
      setApplications(response.data || [])
      setError(null)
    } catch (err) {
      setError(t('applicationsPage.loading'))
      console.error(err)
    } finally {
      setLoading(false)
    }
  }

  const fetchCompanies = async () => {
    try {
      const response = await companyAPI.getAllCompanies()
      setCompanies(response.data || [])
    } catch (err) {
      console.error('Failed to load companies', err)
    }
  }

  useEffect(() => {
    fetchApplications()
    fetchCompanies()
  }, [user])

  const handleSubmit = async (e) => {
    e.preventDefault()
    try {
      const candidateId = user?.candidateProfileId || user?.id
      if (!candidateId) {
        setError(t('applicationsPage.noApplications'))
        return
      }
      await jobApplicationAPI.createApplication(candidateId, {
        companyId: parseInt(formData.companyId),
        jobTitle: formData.jobTitle,
        jobType: parseInt(formData.jobType),
        jobDescription: formData.jobDescription
      })
      setShowForm(false)
      setFormData({ companyId: '', jobTitle: '', jobType: 1, jobDescription: '' })
      fetchApplications()
    } catch (err) {
      setError(err.response?.data?.message || t('applicationsPage.submitApplication'))
      console.error(err)
    }
  }

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value })
  }

  if (loading) {
    return (
      <div className="dashboard-container">
        <div className="card">
          <h2>{t('applicationsPage.title')}</h2>
          <p>{t('common.loading')}</p>
        </div>
      </div>
    )
  }

  return (
    <div className="dashboard-container">
      <div className="dashboard-header">
        <h1>{t('applicationsPage.title')}</h1>
        <button className="btn-primary" onClick={() => setShowForm(!showForm)}>
          {showForm ? t('common.cancel') : t('applicationsPage.newApplication')}
        </button>
      </div>

      {error && (
        <div className="alert alert-error" style={{ marginBottom: '1rem' }}>
          {error}
        </div>
      )}

      {showForm && (
        <div className="card" style={{ marginBottom: '2rem' }}>
          <h3>{t('applicationsPage.submitApplication')}</h3>
          <form onSubmit={handleSubmit} className="application-form">
            <div className="form-group">
              <label htmlFor="companyId">{t('applicationsPage.company')} *</label>
              <select
                id="companyId"
                name="companyId"
                value={formData.companyId}
                onChange={handleChange}
                required
                className="form-control"
              >
                <option value="">{t('applicationsPage.selectCompany')}</option>
                {companies.map((company) => (
                  <option key={company.id} value={company.id}>
                    {company.name}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="jobTitle">{t('applicationsPage.jobTitle')} *</label>
              <input
                type="text"
                id="jobTitle"
                name="jobTitle"
                value={formData.jobTitle}
                onChange={handleChange}
                required
                placeholder={t('applicationsPage.jobTitlePlaceholder')}
                className="form-control"
              />
            </div>

            <div className="form-group">
              <label htmlFor="jobType">{t('applicationsPage.jobType')} *</label>
              <select
                id="jobType"
                name="jobType"
                value={formData.jobType}
                onChange={handleChange}
                required
                className="form-control"
              >
                {jobTypes.map((type) => (
                  <option key={type.value} value={type.value}>
                    {t(type.labelKey)}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label htmlFor="jobDescription">{t('applicationsPage.jobDescription')}</label>
              <textarea
                id="jobDescription"
                name="jobDescription"
                value={formData.jobDescription}
                onChange={handleChange}
                rows="4"
                placeholder={t('applicationsPage.jobDescriptionPlaceholder')}
                className="form-control"
              />
            </div>

            <div className="form-actions">
              <button type="submit" className="btn-primary">
                {t('applicationsPage.submitApplication')}
              </button>
            </div>
          </form>
        </div>
      )}

      <div className="applications-list">
        {applications.length === 0 ? (
          <div className="card">
            <p>{t('applicationsPage.noApplications')}</p>
          </div>
        ) : (
          applications.map((app) => (
            <div key={app.id} className="card application-card">
              <div className="application-header">
                <h3>{app.jobTitle}</h3>
                <span className={`status-badge status-${app.status?.toLowerCase()}`}>
                  {statusLabels[app.status] || app.status}
                </span>
              </div>
              <div className="application-details">
                <p><strong>{t('applicationsPage.company')}:</strong> {app.company?.name || t('common.noData')}</p>
                <p><strong>{t('applicationsPage.jobType')}:</strong> {jobTypes.find(t => t.value === app.jobType)?.label || app.jobType}</p>
                <p><strong>{t('common.loading')}:</strong> {new Date(app.appliedDate).toLocaleDateString()}</p>
                {app.jobDescription && (
                  <p className="description">{app.jobDescription}</p>
                )}
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  )
}

export default ApplicationsPage

