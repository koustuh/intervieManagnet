import apiClient from './apiClient'

const companyAPI = {
  getCompanyById: (id) =>
    apiClient.get(`/companies/${id}`),
  
  getAllCompanies: () =>
    apiClient.get('/companies'),
  
  createCompany: (data) =>
    apiClient.post('/companies', data),
  
  updateCompany: (id, data) =>
    apiClient.put(`/companies/${id}`, data),
  
  deleteCompany: (id) =>
    apiClient.delete(`/companies/${id}`),
  
  searchCompanies: (searchTerm) =>
    apiClient.get('/companies/search', { params: { searchTerm } })
}

export default companyAPI
