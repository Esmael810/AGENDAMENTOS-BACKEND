using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.INFRA.Security;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class CollaboratorsRepository : ICollaboratorsRepository
    {
        private readonly AgendamentoContext _context;
        private readonly DataEncryptionService _dataEncryptionService;
        public CollaboratorsRepository(AgendamentoContext context, DataEncryptionService dataEncryptionService)
        {
            _context = context;
            _dataEncryptionService = dataEncryptionService;

        }
        public async Task<Collaborator> AddAsync(Collaborator collaborator)
        {

            collaborator.Email = _dataEncryptionService.Encrypt(collaborator.Email);
            collaborator.Contact = _dataEncryptionService.Encrypt(collaborator.Contact);

            _context.Collaborators.Add(collaborator);
            await _context.SaveChangesAsync();
            return collaborator;

        }
        public async Task<IEnumerable<Collaborator>> GetAllAsync()
        {
            var collaborators = await _context.Collaborators
            .AsNoTracking()
            .Include(c => c.Category)
            .Include(c => c.Municipality)
            .ToListAsync();

            foreach (var c in collaborators)
            {
                c.Email = _dataEncryptionService.Decrypt(c.Email);
                c.Contact = _dataEncryptionService.Decrypt(c.Contact);
            }
            return collaborators;
        }

        public async Task<Collaborator?> GetByIdAsync(int id)
        {
            var collaborator = await _context.Collaborators
            .AsNoTracking()
           .Include(c => c.Category)
           .Include(c => c.Availabilities)
           .Include(c => c.Schedulings)
           .Include(c => c.Municipality)
           .FirstOrDefaultAsync(c => c.Id == id);

            if (collaborator != null)
            {
                collaborator.Email = _dataEncryptionService.Decrypt(collaborator.Email);
                collaborator.Contact = _dataEncryptionService.Decrypt(collaborator.Contact);
            }
            return collaborator;
        }
        public async Task UpdateAsync(Collaborator collaborator)
        {
            collaborator.Email = _dataEncryptionService.Encrypt(collaborator.Email);
            collaborator.Contact = _dataEncryptionService.Encrypt(collaborator.Contact);

            _context.Collaborators.Update(collaborator);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var collaborator = await _context.Collaborators.FindAsync(id);
            if (collaborator != null)
            {
                _context.Collaborators.Remove(collaborator);
                await _context.SaveChangesAsync();
            }
        }


    }
}