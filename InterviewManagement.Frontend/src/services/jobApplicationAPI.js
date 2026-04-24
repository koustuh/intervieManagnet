import apiClient from './apiClient'

const jobApplicationAPI = {
  getApplicationById: (id) =>
    apiClient.get(`/jobapplications/${id}`),
  
  getCandidateApplications: (candidateId) =>
    apiClient.get(`/jobapplications/candidate/${candidateId}`),
  
  getCompanyApplications: (companyId) =>
    apiClient.get(`/jobapplications/company/${companyId}`),
  
  createApplication: (candidateId, data) =>
    apiClient.post(`/jobapplications?candidateId=${candidateId}`, data),
  
  updateApplication: (id, data) =>
    apiClient.put(`/jobapplications/${id}`, data),
  
  deleteApplication: (id) =>
    apiClient.delete(`/jobapplications/${id}`),
  
  getApplicationsPaginated: (pageNumber, pageSize, candidateId = null) => {
    const params = { pageNumber, pageSize }
    if (candidateId) params.candidateId = candidateId
    return apiClient.get('/jobapplications', { params })
  }
}

export default jobApplicationAPI
