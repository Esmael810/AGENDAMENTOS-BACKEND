using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class GetAllSchedulingUseCase
    {

        private readonly ISchedulingRepository _repository;

        public GetAllSchedulingUseCase(ISchedulingRepository repository)
        {
            _repository = repository;
        }

        /*public async Task<IEnumerable<Scheduling>> GetAllSchedulingAsync()
        {
            return await _repository.GetAllAsync();
        }*/

        public async Task <IEnumerable<SchedulingResponseDTO>> ExecuteAsync()
        {
            var schedulings = await _repository.GetAllAsync();

            return schedulings.Select(s =>
            {
                var availabilities = s.SchedulingAvailabilities?
                .Select(sa => sa.Availability)
                .Where(a => a != null)
                .ToList();

                DateTime? start = (availabilities?.Any() == true) ? availabilities.Min(a => a.Date + a.StartTime) : null;
                DateTime? end = (availabilities?.Any() == true) ? availabilities.Max(a => a.Date + a.EndTime) : null;


                return new SchedulingResponseDTO
                {
                    Id = s.Id,
                    CollaboratorId = s.CollaboratorId,
                    CollaboratorName = s.Collaborator.Name,
                    CategoryName = s.Collaborator.Category.Name,
                    AvailabilityId = (availabilities ?? Enumerable.Empty<Availability>()).Select(a => a.Id).ToList(),
                    Start = start,
                    End = end,
                    Description = s.Description,
                    CalculatedValue = s.CalculatedValue,
                    Status = s.Status
                };

            });
        }
        
    }
}
