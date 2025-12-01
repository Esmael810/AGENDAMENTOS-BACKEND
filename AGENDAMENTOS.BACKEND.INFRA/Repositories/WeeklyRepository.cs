using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport;
using AGENDAMENTOS.BACKEND.INFRA.Database.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AGENDAMENTOS.BACKEND.INFRA.Repositories
{
    public class WeeklyRepository : IWeeklyRepository
    {
        private readonly AgendamentoContext _context;

        public WeeklyRepository(AgendamentoContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WeeklyReportDTO>> GetReportAsync(DateTime start, DateTime end)
        {
            var countAndHours = new[] { SchedulingsStatus.CONFIRMADO, SchedulingsStatus.CONCLUIDO };

            var schedunlinsPeriod = _context.Schedulings
            .Where(s => s.Start >= start && s.End <= end && countAndHours.Contains(s.Status));

            var perfil = await schedunlinsPeriod
            .Include(s => s.Collaborator)
            .ThenInclude(c => c.Category)
            .GroupBy(s => s.CollaboratorId)
            .Select(g => new WeeklyReportDTO
            {
                CollaboratorId = g.Key,
                CollaboratorName = g.First().Collaborator.Name,
                CollaboratorEmail = g.First().Collaborator.Email,
                CategoryName = g.First().Collaborator.Category.Name,
                CompletedShifts = g.Count(s => s.Status == SchedulingsStatus.CONCLUIDO),
                TotalHours = g.Sum(s => (s.End - s.Start).TotalHours),
                TotalValue = g.Sum(s => s.Status == SchedulingsStatus.CONCLUIDO ? s.CalculatedValue : 0.0m),
            }).ToListAsync();
            
            return perfil;
        }
    }
}