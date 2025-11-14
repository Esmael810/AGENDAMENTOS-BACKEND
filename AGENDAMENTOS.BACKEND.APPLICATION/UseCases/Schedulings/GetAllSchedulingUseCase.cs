using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

        public async Task<IEnumerable<Scheduling>> GetAllSchedulingAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
