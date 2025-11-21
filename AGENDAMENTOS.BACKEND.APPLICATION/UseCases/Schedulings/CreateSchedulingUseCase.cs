using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.APPLICATION.Helpers;
using AGENDAMENTOS.BACKEND.DOMAIN.Constants;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings
{
    public class CreateSchedulingUseCase
    {
        private readonly ISchedulingRepository _schedulingrepository;
        private readonly IAvailabilityRepository _availabilityRepository;
        private readonly ICollaboratorsRepository _collaboratorRepository;
       

        public CreateSchedulingUseCase(ISchedulingRepository schedulingRepository, IAvailabilityRepository availabilityRepository, ICollaboratorsRepository collaboratorsRepository /*IValueCalculatorService valueCalculatorService*/)
        {
            _schedulingrepository = schedulingRepository;
            _availabilityRepository = availabilityRepository;
            _collaboratorRepository = collaboratorsRepository;
            
        }

        public Task<object> ExecuteAsync(object createSchedulingDTO)
        {
            throw new NotSupportedException("A criação de agendamentos diretos não é permitida. Use o endpoint de Confirmação de Disponibilidade (ConfirmAvailability) para criar um agendamento após a aprovação do Admin.");

           
        }
    }
}