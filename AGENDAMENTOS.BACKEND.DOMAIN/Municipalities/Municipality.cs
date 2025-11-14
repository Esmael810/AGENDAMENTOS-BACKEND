using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Municipalities
{
    public class Municipality
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int IslandId { get; set; }
        public Island Island { get; set; } = null!;

        public ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();
        public ICollection<Collaborator> Collaborators { get; set; } = new List<Collaborator>();

    }
}