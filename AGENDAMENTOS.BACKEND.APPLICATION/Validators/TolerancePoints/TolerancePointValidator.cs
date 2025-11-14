using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.TolerancePoints;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using FluentValidation;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Validators.TolerancePoints
{
    public class TolerancePointValidator : AbstractValidator<CreateTolerancePointDTO>
    {
        public TolerancePointValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("É necessário informar o nome (motivo para a Tolêrança de Ponto.)");

            RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Deve informar a Data da vigência da Tolêrança de Ponto");

            RuleFor(x => x.StartTime)
            .NotEmpty()
            .WithMessage("Deve informar a hora do início da Tolêrança de Ponto.");

            RuleFor(x => x.EndTime)
            .NotEmpty()
            .WithMessage("Deve informar quando a Tolêrança de Ponto Termina.");

            RuleFor(x => x.Type)
            .NotEmpty()
            .WithMessage("Deve informar para onde a Tolêrança de Ponto e valída(NACIONAL, ILHA ou MUNICIPIO).");

            When(x => x.Type == ToleranceType.ISLAND, () =>
            {
                RuleFor(x => x.IslandId)
                .NotNull()
                .WithMessage("Deve informar qual é a ilha, quando o tipo for ILHA ");
            });

            When(x => x.Type == ToleranceType.MUNICIPALITY, () =>
            {
                RuleFor(x => x.MunicipalityId)
                .NotNull()
                .WithMessage("Deve informar qual é o município, quando o tipo for Municipal");
            });
        }
    }
}