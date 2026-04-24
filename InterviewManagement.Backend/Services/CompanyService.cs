using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InterviewManagement.Backend.DTOs;
using InterviewManagement.Backend.Models;
using InterviewManagement.Backend.Repositories;

namespace InterviewManagement.Backend.Services
{
    public interface ICompanyService
    {
        Task<CompanyDto> GetCompanyByIdAsync(int companyId);
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
        Task<CompanyDto> CreateCompanyAsync(CreateCompanyRequest request);
        Task<CompanyDto> UpdateCompanyAsync(int companyId, UpdateCompanyRequest request);
        Task DeleteCompanyAsync(int companyId);
        Task<IEnumerable<CompanyDto>> SearchCompaniesAsync(string searchTerm);
    }

    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<CompanyDto> GetCompanyByIdAsync(int companyId)
        {
            var company = await _companyRepository.GetByIdAsync(companyId);
            if (company == null)
                throw new InvalidOperationException("Company not found");

            return MapToDto(company);
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            var companies = await _companyRepository.GetAllAsync();
            return companies.Select(MapToDto);
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyRequest request)
        {
            var company = new Company
            {
                Name = request.Name,
                Type = (CompanyType)request.Type,
                Website = request.Website,
                LinkedInUrl = request.LinkedInUrl,
                Logo = request.Logo,
                Description = request.Description,
                Pros = request.Pros,
                Cons = request.Cons,
                HeadquartersLocation = request.HeadquartersLocation,
                EmployeeCount = request.EmployeeCount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _companyRepository.AddAsync(company);
            await _companyRepository.SaveChangesAsync();

            return MapToDto(company);
        }

        public async Task<CompanyDto> UpdateCompanyAsync(int companyId, UpdateCompanyRequest request)
        {
            var company = await _companyRepository.GetByIdAsync(companyId);
            if (company == null)
                throw new InvalidOperationException("Company not found");

            company.Name = request.Name;
            company.Website = request.Website;
            company.LinkedInUrl = request.LinkedInUrl;
            company.Description = request.Description;
            company.Rating = request.Rating;
            company.Pros = request.Pros;
            company.Cons = request.Cons;
            company.HeadquartersLocation = request.HeadquartersLocation;
            company.EmployeeCount = request.EmployeeCount;
            company.UpdatedAt = DateTime.UtcNow;

            _companyRepository.Update(company);
            await _companyRepository.SaveChangesAsync();

            return MapToDto(company);
        }

        public async Task DeleteCompanyAsync(int companyId)
        {
            var company = await _companyRepository.GetByIdAsync(companyId);
            if (company == null)
                throw new InvalidOperationException("Company not found");

            _companyRepository.Delete(company);
            await _companyRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<CompanyDto>> SearchCompaniesAsync(string searchTerm)
        {
            var companies = await _companyRepository.SearchCompaniesAsync(searchTerm);
            return companies.Select(MapToDto);
        }

        private CompanyDto MapToDto(Company company)
        {
            return new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
                Type = company.Type.ToString(),
                Website = company.Website,
                LinkedInUrl = company.LinkedInUrl,
                Description = company.Description,
                Rating = company.Rating,
                Pros = company.Pros,
                Cons = company.Cons,
                HeadquartersLocation = company.HeadquartersLocation,
                EmployeeCount = company.EmployeeCount
            };
        }
    }
}
