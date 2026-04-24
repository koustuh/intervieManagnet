using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InterviewManagement.Backend.DTOs;
using InterviewManagement.Backend.Services;

namespace InterviewManagement.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class JobApplicationsController : ControllerBase
    {
        private readonly IJobApplicationService _applicationService;

        public JobApplicationsController(IJobApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JobApplicationDto>> GetApplication(int id)
        {
            try
            {
                var application = await _applicationService.GetApplicationByIdAsync(id);
                return Ok(application);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("candidate/{candidateId}")]
        public async Task<ActionResult<IEnumerable<JobApplicationDto>>> GetCandidateApplications(int candidateId)
        {
            var applications = await _applicationService.GetCandidateApplicationsAsync(candidateId);
            return Ok(applications);
        }

        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<JobApplicationDto>>> GetCompanyApplications(int companyId)
        {
            var applications = await _applicationService.GetCompanyApplicationsAsync(companyId);
            return Ok(applications);
        }

        [HttpPost]
        public async Task<ActionResult<JobApplicationDto>> CreateApplication(
            [FromQuery] int candidateId,
            [FromBody] CreateJobApplicationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var application = await _applicationService.CreateApplicationAsync(candidateId, request);
                return CreatedAtAction(nameof(GetApplication), new { id = application.Id }, application);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<JobApplicationDto>> UpdateApplication(
            int id,
            [FromBody] UpdateJobApplicationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var application = await _applicationService.UpdateApplicationAsync(id, request);
                return Ok(application);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            try
            {
                await _applicationService.DeleteApplicationAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<JobApplicationDto>>> GetApplicationsPaginated(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? candidateId = null)
        {
            var result = await _applicationService.GetApplicationsPaginatedAsync(pageNumber, pageSize, candidateId);
            return Ok(result);
        }
    }
}
