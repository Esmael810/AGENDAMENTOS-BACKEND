using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators;
using FluentValidation;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators
{
    public class ChangeIdentificationCodeValidator : AbstractValidator<ChangeIdentificationCodeRequest>
    {

        public ChangeIdentificationCodeValidator()
        {
            RuleFor(x => x.NewIdentificationCode)
            .NotEmpty()
            .WithMessage("O código de identificação não pode estar vazio.");

            RuleFor(x => x.NewIdentificationCode)
            .Must(IdentificationCodeValidator.IsCodeFormatValid)
            .WithMessage("O código de identificação deve ser alfanumérico e ter exatamente 8 caracteres (A-Z, 0-9).");
      
        }

    }
}