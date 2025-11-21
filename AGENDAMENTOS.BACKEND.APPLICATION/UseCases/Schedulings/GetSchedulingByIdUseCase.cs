using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class GetSchedulingByIdUseCase
    {
        private readonly ISchedulingRepository _repository;

        public GetSchedulingByIdUseCase(ISchedulingRepository repository)
        {
            _repository = repository;
        }

        public async Task<SchedulingResponseDTO?> ExecuteAsync(int id)
        {

            var scheduling = await _repository.GetByIdAsync(id);
            if (scheduling == null)
            {
                return null;
            }

            var availabilities = scheduling.SchedulingAvailabilities?
            .Select(sa => sa.Availability)
            .Where(a => a != null)
            .ToList() ?? new List<Availability>();

            DateTime? start = (availabilities.Any() == true) ? availabilities.Min(a => a.Date + a.StartTime) : null;
            DateTime? end = (availabilities.Any() == true) ? availabilities.Max(a => a.Date + a.EndTime) : null;

            return new SchedulingResponseDTO
            {
                Id = scheduling.Id,
                CollaboratorId = scheduling.CollaboratorId,
                CollaboratorName = scheduling.Collaborator.Name,
                CategoryName = scheduling.Collaborator.Category.Name,
                AvailabilityId = availabilities.Select(a => a.Id).ToList(),
                Start = start,
                End = end,
                Description = scheduling.Description,
                CalculatedValue = scheduling.CalculatedValue,
                Status = scheduling.Status,

            };
        }

        //return await _repository.GetByIdAsync(id);
    }

}