using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Schedulings
{
    public interface ISchedulingRepository
    {

        Task<Scheduling> AddAsync(Scheduling scheduling);
        Task<Scheduling?> GetByIdAsync(int id);
        Task<IEnumerable<Scheduling>> GetByCollaborator(int collaboratorId);
        Task<IEnumerable<Scheduling>> GetAllAsync();
        Task UpdateAsync(Scheduling scheduling);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(Expression<Func<Scheduling, bool>> predicate);
        Task<IEnumerable<Scheduling>> GetCompletedByCollaboratorIdAsync(int collaboratorId);


        //Task<int> CountAcceptedByCollaboratAsync(int collaboratorId);
        //Task<int> CountCancelledByCollaboratorAsync(int collaboratorId);
        // Task<decimal> SumValueAcceptedByCollaboratorAsync(int collaboratorId);
        //Task<decimal> SumValueCancelledByCollaboratorAsync(int collaboratorId);

    }
}
