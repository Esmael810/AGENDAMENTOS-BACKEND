using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class UpdateCollaboratorDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
       // public string Category { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public int Nif { get; set; }
        public int CategoryId { get; set; }
        public int MunicipalityId { get; set; }

    }
}