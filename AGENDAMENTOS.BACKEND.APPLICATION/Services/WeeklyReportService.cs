using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.WeeklyReports;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport;
using Microsoft.Extensions.Logging;
using FluentValidation;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class WeeklyReportService : IWeeklyReportService
    {
        private readonly IWeeklyRepository _weeklyRepository;
        private readonly IPdfGenerator _pdfGenerator;
        // private readonly IEmailSender _emailSender;
        private readonly ILogger<WeeklyReportService> _logger;

        private readonly IHolidayService _holidayService;
        private readonly IToleraceGenerateService _toleraceGenerateService;
        private readonly ICollaboratorService _collaboratorService;

        public WeeklyReportService(IWeeklyRepository weeklyRepository, IPdfGenerator pdfGenerator, ILogger<WeeklyReportService> logger, IHolidayService holidayService, IToleraceGenerateService toleraceGenerateService, ICollaboratorService collaboratorService /*IEmailSender emailSender, */)
        {
            _weeklyRepository = weeklyRepository;
            _pdfGenerator = pdfGenerator;
            //_emailSender = emailSender;
            _logger = logger;
            _holidayService = holidayService;
            _toleraceGenerateService = toleraceGenerateService;
            _collaboratorService = collaboratorService;
        }
        public async Task GenerateAndRegisterReportsAsync()
        {
            DateTime today = DateTime.Today;
            DateTime end = today.Date.AddDays(1).AddTicks(-1);


            DateTime start = today.AddDays(-(int)today.DayOfWeek - 6);
            start = start.Date;

            _logger.LogInformation("Período de busca: {Start} a {End}",
            start.ToShortDateString(), end.ToShortDateString());

            var reportsData = await _weeklyRepository.GetReportAsync(start, end);

            if (!reportsData.Any())
            {
                _logger.LogWarning("Nenhum agendamento encontrado na semana passada.");
                return;
            }

            foreach (var reportDTO in reportsData)
            {
                var (islandId, municipalityId) = await _collaboratorService.GetLocationAsync(reportDTO.CollaboratorId);

                foreach (var detail in reportDTO.SchedulingsDetails)
                {
                    if (detail.Status == SchedulingsStatus.CONCLUIDO.ToString() || detail.Status == SchedulingsStatus.CONFIRMADO.ToString())
                    {
                        await FillObservationAsync(detail, islandId, municipalityId);
                    }
                }
            }
            foreach (var reportDTO in reportsData)
            {
                if (string.IsNullOrWhiteSpace(reportDTO.CollaboratorEmail))
                {
                    _logger.LogError("Colaborador {Name} não possui e-mail cadastrado. Pulando.",
                        reportDTO.CollaboratorName);
                    continue;
                }

                byte[] pdfBytes = await _pdfGenerator.GeneretePdf(reportDTO);

                /* await _emailSender.SendReport(
                     reportDTO.CollaboratorEmail,
                     pdfBytes,
                     reportDTO.CollaboratorName,
                     reportDTO.CategoryName
                 );*/

                _logger.LogInformation(
                    "Relatório gerado e enviado com sucesso para: {Name} ({Email})",
                    reportDTO.CollaboratorName,
                    reportDTO.CollaboratorEmail
                );
            }

            _logger.LogInformation("Processo de relatórios semanais finalizado com sucesso.");
        }

        private async Task FillObservationAsync(SchedulingsDetailsDTO detail, int? islandId, int? municipalityId)
        {
            var observations = new List<string>();

            string holidayNote = await _holidayService.CheckAndGetObservationAsync(detail.Start.Date, municipalityId);
            if (!string.IsNullOrEmpty(holidayNote))
            {
                observations.Add(holidayNote);
            }

            string tolerancNote = await _toleraceGenerateService.CheckAndGetObservationAsync(detail.Start, detail.End, islandId, municipalityId);

            if (!string.IsNullOrEmpty(tolerancNote))
            {
                observations.Add(tolerancNote);
            }
            detail.Observations = string.Join(" | ", observations);
        }
    }
}