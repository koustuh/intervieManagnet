import apiClient from './apiClient'

const authAPI = {
  login: (email, password) =>
    apiClient.post('/auth/login', { email, password }),
  
  register: (firstName, lastName, email, password, phoneNumber, role) =>
    apiClient.post('/auth/register', {
      firstName,
      lastName,
      email,
      password,
      phoneNumber,
      role
    }),
  
  getCurrentUser: () =>
    apiClient.get('/auth/me'),
  
  logout: () => {
    localStorage.removeItem('authToken')
    localStorage.removeItem('user')
  }
}

export default authAPI
