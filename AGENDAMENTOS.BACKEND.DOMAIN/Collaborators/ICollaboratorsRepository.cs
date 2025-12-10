using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Repositories
{
    public interface ICollaboratorsRepository
    {
        Task<Collaborator> AddAsync(Collaborator collaborator);
        Task<IEnumerable<Collaborator>> GetAllAsync();
        Task<Collaborator?> GetByIdAsync(int id);
        Task UpdateAsync(Collaborator collaborator);
        Task DeleteAsync(int id);
        Task<Collaborator?> GetByIdentificationCodeAsync(string code);
        Task<bool> IsIdentificationCodeUniqueAsync(string code);

        Task<(int? islandId, int? municipalityId)> GetLocationByIdAsync(int collaboratorId);

        //Task UpdateIdentificationCodeAsync(int collaboratorId, string newcode);


    }

}