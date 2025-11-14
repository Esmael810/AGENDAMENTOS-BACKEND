using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Availabilities;
using FluentValidation;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Validators.CreateAvailabilityValidator
{
    public class CreateAvailabilityValidator : AbstractValidator<CreateAvailabilityDTO>
    {
        public CreateAvailabilityValidator()
        {
            RuleFor(x => x.CollaboratorId)
            .GreaterThan(0)
            .WithMessage("O colaborator é obrigatório");

            RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("A data é obrigatória")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("A data deve ser no futuro");

            RuleFor(x => x.StartTime)
            .NotEmpty()
            .WithMessage("A data de inicio e obrigatório");

            RuleFor(x => x.EndTime)
            //.NotEmpty()
            //hhhhhhhhhhhhh
            .Must(x => true)
            .WithMessage("A data do fim é obrigatório");
           // .GreaterThan(x => x.StartTime)
           // .WithMessage("A data do fim deve ser posterior a data do inicio");

            RuleFor(x => x)
            .Must(x =>
            {
                var start = x.Date + x.StartTime;
                return start > DateTime.UtcNow;
            })
    
            .WithMessage("A disponibilidde deve ser no futuro.");
        }
    }
}