using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InterviewManagement.Backend.DTOs;
using InterviewManagement.Backend.Models;
using InterviewManagement.Backend.Repositories;

namespace InterviewManagement.Backend.Services
{
    public interface IInterviewService
    {
        Task<InterviewDto> GetInterviewByIdAsync(int interviewId);
        Task<IEnumerable<InterviewDto>> GetInterviewsByApplicationAsync(int applicationId);
        Task<IEnumerable<InterviewDto>> GetInterviewsByInterviewerAsync(int interviewerId);
        Task<InterviewDto> CreateInterviewAsync(CreateInterviewRequest request);
        Task<InterviewDto> UpdateInterviewAsync(int interviewId, UpdateInterviewRequest request);
        Task DeleteInterviewAsync(int interviewId);
    }

    public class InterviewService : IInterviewService
    {
        private readonly IInterviewRepository _interviewRepository;

        public InterviewService(IInterviewRepository interviewRepository)
        {
            _interviewRepository = interviewRepository;
        }

        public async Task<InterviewDto> GetInterviewByIdAsync(int interviewId)
        {
            var interview = await _interviewRepository.GetInterviewWithDetailsAsync(interviewId);
            if (interview == null)
                throw new InvalidOperationException("Interview not found");

            return MapToDto(interview);
        }

        public async Task<IEnumerable<InterviewDto>> GetInterviewsByApplicationAsync(int applicationId)
        {
            var interviews = await _interviewRepository.GetInterviewsByApplicationAsync(applicationId);
            return interviews.Select(MapToDto);
        }

        public async Task<IEnumerable<InterviewDto>> GetInterviewsByInterviewerAsync(int interviewerId)
        {
            var interviews = await _interviewRepository.GetInterviewsByInterviewerAsync(interviewerId);
            return interviews.Select(MapToDto);
        }

        public async Task<InterviewDto> CreateInterviewAsync(CreateInterviewRequest request)
        {
            var interview = new Interview
            {
                JobApplicationId = request.JobApplicationId,
                InterviewerId = request.InterviewerId,
                HRId = request.HRId,
                ScheduledDate = request.ScheduledDate,
                Location = request.Location,
                MeetingLink = request.MeetingLink,
                RoundNumber = request.RoundNumber,
                Status = InterviewStatus.Scheduled,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _interviewRepository.AddAsync(interview);
            await _interviewRepository.SaveChangesAsync();

            return MapToDto(interview);
        }

        public async Task<InterviewDto> UpdateInterviewAsync(int interviewId, UpdateInterviewRequest request)
        {
            var interview = await _interviewRepository.GetByIdAsync(interviewId);
            if (interview == null)
                throw new InvalidOperationException("Interview not found");

            interview.Status = (InterviewStatus)request.Status;
            interview.ActualDate = request.ActualDate;
            interview.Feedback = request.Feedback;
            interview.Rating = request.Rating;
            interview.UpdatedAt = DateTime.UtcNow;

            _interviewRepository.Update(interview);
            await _interviewRepository.SaveChangesAsync();

            return MapToDto(interview);
        }

        public async Task DeleteInterviewAsync(int interviewId)
        {
            var interview = await _interviewRepository.GetByIdAsync(interviewId);
            if (interview == null)
                throw new InvalidOperationException("Interview not found");

            _interviewRepository.Delete(interview);
            await _interviewRepository.SaveChangesAsync();
        }

        private InterviewDto MapToDto(Interview interview)
        {
            return new InterviewDto
            {
                Id = interview.Id,
                JobApplicationId = interview.JobApplicationId,
                InterviewerId = interview.InterviewerId,
                HRId = interview.HRId,
                Status = interview.Status.ToString(),
                ScheduledDate = interview.ScheduledDate,
                ActualDate = interview.ActualDate,
                Location = interview.Location,
                MeetingLink = interview.MeetingLink,
                RoundNumber = interview.RoundNumber,
                Feedback = interview.Feedback,
                Rating = interview.Rating
            };
        }
    }
}
