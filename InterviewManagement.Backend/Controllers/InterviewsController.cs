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
    public class InterviewsController : ControllerBase
    {
        private readonly IInterviewService _interviewService;

        public InterviewsController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InterviewDto>> GetInterview(int id)
        {
            try
            {
                var interview = await _interviewService.GetInterviewByIdAsync(id);
                return Ok(interview);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("application/{applicationId}")]
        public async Task<ActionResult<IEnumerable<InterviewDto>>> GetInterviewsByApplication(int applicationId)
        {
            var interviews = await _interviewService.GetInterviewsByApplicationAsync(applicationId);
            return Ok(interviews);
        }

        [HttpGet("interviewer/{interviewerId}")]
        public async Task<ActionResult<IEnumerable<InterviewDto>>> GetInterviewsByInterviewer(int interviewerId)
        {
            var interviews = await _interviewService.GetInterviewsByInterviewerAsync(interviewerId);
            return Ok(interviews);
        }

        [HttpPost]
        [Authorize(Roles = "HR,Admin,SuperAdmin")]
        public async Task<ActionResult<InterviewDto>> CreateInterview([FromBody] CreateInterviewRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var interview = await _interviewService.CreateInterviewAsync(request);
                return CreatedAtAction(nameof(GetInterview), new { id = interview.Id }, interview);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "HR,Admin,SuperAdmin")]
        public async Task<ActionResult<InterviewDto>> UpdateInterview(
            int id,
            [FromBody] UpdateInterviewRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var interview = await _interviewService.UpdateInterviewAsync(id, request);
                return Ok(interview);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "HR,Admin,SuperAdmin")]
        public async Task<IActionResult> DeleteInterview(int id)
        {
            try
            {
                await _interviewService.DeleteInterviewAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
