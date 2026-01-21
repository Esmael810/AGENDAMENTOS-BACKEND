using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;
using AGENDAMENTOS.BACKEND.DOMAIN.Repositories;
using AGENDAMENTOS.BACKEND.INFRA.Security;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class CollaboratorsRepository : ICollaboratorsRepository
    {
        private readonly AgendamentoContext _context;
        private readonly IDataEncryptionService _dataEncryptionService;
        public CollaboratorsRepository(AgendamentoContext context, IDataEncryptionService dataEncryptionService)
        {
            _context = context;
            _dataEncryptionService = dataEncryptionService;

        }
        public async Task<Collaborator> AddAsync(Collaborator collaborator)
        {

            collaborator.Email = _dataEncryptionService.Encrypt(collaborator.Email);
            collaborator.Contact = _dataEncryptionService.Encrypt(collaborator.Contact);
            collaborator.Nif = _dataEncryptionService.Encrypt(collaborator.Nif);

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
            .ThenInclude(m => m.Island)
            .ToListAsync();

            foreach (var c in collaborators)
            {
                c.Email = _dataEncryptionService.Decrypt(c.Email);
                c.Contact = _dataEncryptionService.Decrypt(c.Contact);
                c.Nif = _dataEncryptionService.Decrypt(c.Nif);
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
                collaborator.Nif = _dataEncryptionService.Decrypt(collaborator.Nif);
            }
            return collaborator;
        }
        public async Task UpdateAsync(Collaborator collaborator)
        {
            collaborator.Email = _dataEncryptionService.Encrypt(collaborator.Email);
            collaborator.Contact = _dataEncryptionService.Encrypt(collaborator.Contact);
            collaborator.Nif = _dataEncryptionService.Encrypt(collaborator.Nif);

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

        public async Task<Collaborator?> GetByIdWithCategoryAsync(int id)
        {
            var collaborator = await _context.Collaborators
            .Include(c => c.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

            if (collaborator != null)
            {
                collaborator.Email = _dataEncryptionService.Decrypt(collaborator.Email);
                collaborator.Contact = _dataEncryptionService.Decrypt(collaborator.Contact);
                collaborator.Nif = _dataEncryptionService.Decrypt(collaborator.Nif);
            }
            return collaborator;
        }

        public async Task<Collaborator?> GetByIdentificationCodeAsync(string code)
        {

            var collaborator = await _context.Collaborators
                .Include(c => c.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdentificationCode == code);

            if (collaborator != null)
            {
                collaborator.Email = _dataEncryptionService.Decrypt(collaborator.Email);
                collaborator.Contact = _dataEncryptionService.Decrypt(collaborator.Contact);
                collaborator.Nif = _dataEncryptionService.Decrypt(collaborator.Nif);
            }
            return collaborator;
        }

        public async Task<bool> IsIdentificationCodeUniqueAsync(string code)
        {
            return await _context.Collaborators.AnyAsync(c => c.IdentificationCode == code);
        }

        public async Task<(int? islandId, int? municipalityId)> GetLocationByIdAsync(int collaboratorId)
        {
            var location = await _context.Collaborators
            .Where(c => c.Id == collaboratorId)
            .Select(c => new { c.IslandId, c.MunicipalityId })
            .AsNoTracking()
            .FirstOrDefaultAsync();

            if (location == null)
            {
                return (null, null);
            }

            return (location.IslandId, location.MunicipalityId);
        }

    }
}