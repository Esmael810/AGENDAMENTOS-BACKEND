using AGENDAMENTOS.BACKEND.DOMAIN.CalculateRules;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Categories
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public CalculateRule CalculateRule { get; set; } = null!;
        public ICollection<Collaborator>? Collaborators { get; set; } = new List<Collaborator>();
     
    }
}