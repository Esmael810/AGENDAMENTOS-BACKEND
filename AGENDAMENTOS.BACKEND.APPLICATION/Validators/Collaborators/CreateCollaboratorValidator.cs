using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using FluentValidation;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators
{
    public class CreateCollaboratorValidator : AbstractValidator<CreateCollaboratorDTO>
    {
        public CreateCollaboratorValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("O nome do colaborador é obrigatório.");

            RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("A categoria do colaborador é obrigatória.");

            RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("O Email do colaborador é obrigatório.")
            .EmailAddress()
            .WithMessage("O formato do Email é inválido.");

            RuleFor(x => x.Contact)
            .NotEmpty()
            .WithMessage("O Contato do colaborador é obrigatório.")
            .MinimumLength(7)
            .WithMessage("O Contato deve ter no minino 7 dígitos.");

            RuleFor(x => x.Nif)
            .NotEmpty()
            .WithMessage("O Nif do Colaborador é obrigatório.")
            .Length(9)
            .WithMessage("O Nif deve ter 9 digitos.")
            .Must(nif => nif.All(char.IsDigit))
            .WithMessage("O Nif deve conter apenas números.");

            RuleFor(x => x.IdentificationCode)
            
            .NotEmpty()
            .WithMessage("O código de Identificação inicial é obrigatório.");

            RuleFor(x => x.IdentificationCode)
            .Must(IdentificationCodeValidator.IsCodeFormatValid)
            .WithMessage("O código inicial alfanumerico deve ter exatamente 8 caracteres (A-Z, 0-9).");
        }
    }
}