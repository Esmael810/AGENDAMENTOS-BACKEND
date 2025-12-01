using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class ChangeIdentificationCodeRequest
    {
        public string NewIdentificationCode { get; set; } = string.Empty;
    }
}