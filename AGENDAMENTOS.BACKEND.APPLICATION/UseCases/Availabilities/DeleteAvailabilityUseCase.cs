using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities
{
    public class DeleteAvailabilityUseCase
    {
        private readonly IAvailabilityRepository _availabilityRepository;

        public DeleteAvailabilityUseCase(IAvailabilityRepository availabilityRepository)
        {
            _availabilityRepository = availabilityRepository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var existingAvailability = await _availabilityRepository.GetByIdAsync(id);
            if (existingAvailability == null)
            {
                throw new DomainNotFoundException<Availability>(id);
            }
            await _availabilityRepository.DeleteAsync(id);
            return true;
        }
    }
}