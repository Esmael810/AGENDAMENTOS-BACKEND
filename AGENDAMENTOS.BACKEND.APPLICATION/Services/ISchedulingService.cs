using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
  public interface ISchedulingService
  {
    //public Task<SchedulingResponseDTO> CreateAsync(CreateSchedulingDTO schedulingDTO);

    Task<IEnumerable<SchedulingResponseDTO>> GetAllAsync();
    Task<SchedulingResponseDTO?> GetByIdAsync(int id);
    //  Task<IEnumerable<SchedulingResponseDTO>> GetByCollaboratorIdAsync(int collaboratorId);

    //Task ConfirmAsync(int schedulingId, bool isAdmin);
    Task<SchedulingResponseDTO> CancelAsync(int schedulingId, bool isAdmin);

    Task<SchedulingResponseDTO> FinalizeScheduling(int schedulingId, bool isAdmin);
    Task UpdateAsync(UpdateSchedulingDTO updateSchedulingDTO);
    Task<bool> DeleteAsync(int id);
  }
}