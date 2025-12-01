using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class IdentifyCollaboratorResponse
    {
        public int CollaboratorId { get; set; }
        public string CollaboratorName { get; set; } = string.Empty;
    }
}