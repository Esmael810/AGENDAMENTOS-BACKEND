using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Availabilities
{
    public interface IAvailabilityRepository
    {
        public Task<Availability> AddAsync(Availability availability);
        public Task<Availability?> GetByIdAsync(int id);
        public Task<IEnumerable<Availability>> GetByCollaboratorAsync(int CollaboratorId);
        Task<IEnumerable<Availability>> GetBySchedulingIdAsync(int schedulingId);
        public Task UpdateAsync(int id, Availability updateAvailability);
        Task UpdateBaseAsync(IEnumerable<Availability> availabilities);
        public Task DeleteAsync(int id);

        Task<IEnumerable<Availability>> GetByCollaboratorAndDateAsync(int collaboratorId, DateTime date);

        Task<IEnumerable<Availability>> GetByCategoryAndDateAsync(int categoryId, DateTime date);

        Task<int> CountPedingAvailabilityByCollaborator(int collaboratorId);

        Task<IEnumerable<Availability>> GetPedingAvailabilityByCollaborator(int collaboratorId);

        Task<IEnumerable<Availability>> GetConfirmedByCollaboratorAsync(int collaboratorId);

        Task<IEnumerable<Availability>> GetAllAsync();





        //Task CancelAsync(int id);
    }
}