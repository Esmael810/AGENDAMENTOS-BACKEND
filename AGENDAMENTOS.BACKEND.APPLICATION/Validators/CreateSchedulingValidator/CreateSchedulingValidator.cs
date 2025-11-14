using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Schedulings;
using FluentValidation;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Validators.CreateSchedulingValidator
{
    public class CreateSchedulingValidator :AbstractValidator<CreateSchedulingDTO>
    {
        public CreateSchedulingValidator()
        {
            RuleFor(x => x.CollaboratorId)
            .GreaterThan(0)
            .WithMessage("O colaborador é obrigatório.");

            RuleFor(x => x.AvailabilityId)
            .NotEmpty()
            .WithMessage("E necessário informar a disponibilidade.");

            RuleFor(x => x.Start)
            .NotEmpty()
            .WithMessage("A data do inicio é obrigatório")
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("A data do inicio deve ser no futuro.");

            RuleFor(x => x.End)
            .NotEmpty()
            .WithMessage("A data do fim e obrigatório.")
            .GreaterThan(x => x.Start)
            .WithMessage("A data do fim deve ser posterior a data de inicio.");
        }
    }
}