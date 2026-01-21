using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Collaborators
{
    public class CollaboratorResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Nif { get; set; } = string.Empty;
        public int MunicipalityId { get; set; }
        public string Municipality { get; set; } = string.Empty;
        public int IslandId { get; set; }
        public string Island { get; set; } = string.Empty;
        public string IdentificationCode { get; set; } = string.Empty;
    }
}