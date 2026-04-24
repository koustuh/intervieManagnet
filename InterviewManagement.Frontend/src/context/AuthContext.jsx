import React, { createContext, useContext, useState, useCallback } from 'react'
import authAPI from '../services/authAPI'
import i18n from '../i18n'

const AuthContext = createContext(null)

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(() => {
    const saved = localStorage.getItem('user')
    return saved ? JSON.parse(saved) : null
  })
  const [token, setToken] = useState(() => localStorage.getItem('authToken'))
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState(null)

  const login = useCallback(async (email, password) => {
    setLoading(true)
    setError(null)
    try {
      const response = await authAPI.login(email, password)
      const { data } = response
      const userData = {
        id: data.id,
        email: data.email,
        firstName: data.firstName,
        lastName: data.lastName,
        role: data.role,
        token: data.token,
        candidateProfileId: data.candidateProfileId,
        hrProfileId: data.hrProfileId
      }
      localStorage.setItem('authToken', data.token)
      localStorage.setItem('user', JSON.stringify(userData))
      setToken(data.token)
      setUser(userData)
      return userData
    } catch (err) {
      const message = err.response?.data?.message || i18n.t('auth.loginFailed')
      setError(message)
      throw err
    } finally {
      setLoading(false)
    }
  }, [])

  const register = useCallback(async (firstName, lastName, email, password, phoneNumber, role) => {
    setLoading(true)
    setError(null)
    try {
      const response = await authAPI.register(firstName, lastName, email, password, phoneNumber, role)
      return response.data
    } catch (err) {
      const message = err.response?.data?.message || i18n.t('auth.registerFailed')
      setError(message)
      throw err
    } finally {
      setLoading(false)
    }
  }, [])

  const logout = useCallback(() => {
    authAPI.logout()
    setUser(null)
    setToken(null)
  }, [])

  const isAuthenticated = !!token && !!user
  const isCandidate = user?.role === 'Candidate'
  const isHR = user?.role === 'HR'
  const isAdmin = user?.role === 'Admin' || user?.role === 'SuperAdmin'
  const isSuperAdmin = user?.role === 'SuperAdmin'

  return (
    <AuthContext.Provider value={{
      user,
      token,
      loading,
      error,
      login,
      register,
      logout,
      isAuthenticated,
      isCandidate,
      isHR,
      isAdmin,
      isSuperAdmin
    }}>
      {children}
    </AuthContext.Provider>
  )
}

export const useAuth = () => {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider')
  }
  return context
}
