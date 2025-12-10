using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport;
using AGENDAMENTOS.BACKEND.DOMAIN.Categories;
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
            var counterAndHours = new[] { SchedulingsStatus.CONFIRMADO, SchedulingsStatus.CONCLUIDO };

            var schedulinsPeriod = _context.Schedulings.Where(s => s.Start >= start && s.End <= end && counterAndHours.Contains(s.Status));

            var perfil = await schedulinsPeriod
            .Include(s => s.Collaborator)
            .ThenInclude(c => c.Category)
            .GroupBy(s => s.CollaboratorId)
            .Select(a => new WeeklyReportDTO
            {
                CollaboratorId = a.Key,
                CollaboratorName = a.First().Collaborator.Name,
                CollaboratorEmail = a.First().Collaborator.Email,
                CategoryName = a.First().Collaborator.Category.Name,

                ReservedShifts = a.Count(s => s.Status == SchedulingsStatus.CONFIRMADO),
                CompletedShifts = a.Count(s => s.Status == SchedulingsStatus.CONCLUIDO),

                TotalHours = a.Sum(s => (s.End - s.Start).TotalHours),
                TotalValue = a.Sum(s => s.Status == SchedulingsStatus.CONCLUIDO ? s.CalculatedValue : 0.0m),


                SchedulingsDetails = a.Select(s => new SchedulingsDetailsDTO
                {
                    Start = s.Start,
                    End = s.End,
                    Status = s.Status.ToString(),
                    CalculatedValue = s.CalculatedValue,
                    Observations = string.Empty

                }).ToList()

            }).ToListAsync();

            return perfil;
        }

    }
}