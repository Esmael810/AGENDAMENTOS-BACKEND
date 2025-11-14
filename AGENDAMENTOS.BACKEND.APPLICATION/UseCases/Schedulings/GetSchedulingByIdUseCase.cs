using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

        public async Task<Scheduling?> GetSchedulingByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}