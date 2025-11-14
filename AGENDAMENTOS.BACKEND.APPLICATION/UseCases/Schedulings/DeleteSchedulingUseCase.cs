using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class DeleteSchedulingUseCase
    {
        private readonly ISchedulingRepository _repository;

        public DeleteSchedulingUseCase(ISchedulingRepository repository)
        {
            _repository = repository;
        }


        public async Task<bool> ExecuteAsync(int id)
        {
           var scheduling = await _repository.GetByIdAsync(id);

            if (scheduling == null)
            {
                throw new DomainNotFoundException<Scheduling>(id);
            }

            await _repository.DeleteAsync(id);
            return true; 
        }
    }
}