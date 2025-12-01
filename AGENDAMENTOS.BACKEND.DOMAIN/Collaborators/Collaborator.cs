using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Dynamic;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
using AGENDAMENTOS.BACKEND.DOMAIN.Islands;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;


namespace AGENDAMENTOS.BACKEND.DOMAIN.Collaborators
{
    public class Collaborator
    {
        public int Id { get; set; }
        public string IdentificationCode { get; private set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string Nif { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int IslandId { get; set; }
        public int MunicipalityId { get; set; }
        public Municipality Municipality { get; set; } = null!;

        public ICollection<Availability>? Availabilities { get; set; } = new List<Availability>();
        public ICollection<Scheduling>? Schedulings { get; set; } = new List<Scheduling>();


        public Collaborator() { }

        public Collaborator(string identificationCode)
        {
            IdentificationCode = identificationCode;
        }
        
        public void UpdateIdentificationCode(string newCode)
        {
            if (string.IsNullOrWhiteSpace(newCode))
            {
                throw new ArgumentNullException(nameof(newCode), "O codigo de identificação não pode ser vazio.");
            }

            IdentificationCode = newCode;
        }

    }

    
}