import React from 'react'
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import { useTranslation } from 'react-i18next'
import { AuthProvider } from './context/AuthContext'
import ProtectedRoute from './components/ProtectedRoute'
import Layout from './components/Layout'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import CandidateDashboard from './pages/CandidateDashboard'
import HRDashboard from './pages/HRDashboard'
import AdminDashboard from './pages/AdminDashboard'
import ApplicationsPage from './pages/ApplicationsPage'
import './styles/globals.css'
import './styles/layout.css'

const UnauthorizedPage = () => {
  const { t } = useTranslation()
  return (
    <div className="card" style={{ maxWidth: '600px', margin: '50px auto' }}>
      <h2>{t('unauthorized.title')}</h2>
      <p>{t('unauthorized.message')}</p>
      <a href="/dashboard" className="btn-primary">{t('unauthorized.goBack')}</a>
    </div>
  )
}

function App() {
  return (
    <Router>
      <AuthProvider>
        <Routes>
          {/* Public Routes */}
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          
          {/* Protected Routes */}
          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <Layout>
                  <div>
                    <CandidateDashboard />
                  </div>
                </Layout>
              </ProtectedRoute>
            }
          />
          
          <Route
            path="/applications"
            element={
              <ProtectedRoute>
                <Layout>
                  <ApplicationsPage />
                </Layout>
              </ProtectedRoute>
            }
          />
          
          <Route path="/unauthorized" element={<UnauthorizedPage />} />
          <Route path="/" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </AuthProvider>
    </Router>
  )
}

export default App
