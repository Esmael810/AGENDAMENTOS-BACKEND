using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
//using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.WeeklyReports;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using AGENDAMENTOS.BACKEND.DOMAIN.WeeklyReport;
using Microsoft.Extensions.Logging;
using FluentValidation;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.APPLICATION.Settings;
using Microsoft.Extensions.Options;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;


namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class WeeklyReportService : IWeeklyReportService
    {
        private readonly IWeeklyRepository _weeklyRepository;
        private readonly IPdfGenerator _pdfGenerator;
        private readonly IEmailService _emailService;
        private readonly ILogger<WeeklyReportService> _logger;
        private readonly IHolidayService _holidayService;
        private readonly IToleraceGenerateService _toleraceGenerateService;
        private readonly ICollaboratorService _collaboratorService;
        private readonly ReportSettings _reportSettings;
        private readonly IDataEncryptionService _dataEncryptionService;



        public WeeklyReportService(IWeeklyRepository weeklyRepository, IPdfGenerator pdfGenerator, ILogger<WeeklyReportService> logger, IHolidayService holidayService, IToleraceGenerateService toleraceGenerateService, ICollaboratorService collaboratorService, IEmailService emailService, IOptions<ReportSettings> reportSenttings, IDataEncryptionService dataEncryptionService)
        {
            _weeklyRepository = weeklyRepository;
            _pdfGenerator = pdfGenerator;
            _emailService = emailService;
            _logger = logger;
            _holidayService = holidayService;
            _toleraceGenerateService = toleraceGenerateService;
            _collaboratorService = collaboratorService;
            _reportSettings = reportSenttings.Value;
            _dataEncryptionService = dataEncryptionService;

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

                string decryptedEmail;
                try
                {
                    decryptedEmail = _dataEncryptionService.Decrypt(reportDTO.CollaboratorEmail);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Erro ao discriptografar o email do {Nome}", reportDTO.CategoryName
                    );
                    continue;
                }


                byte[] pdfBytes = await _pdfGenerator.GeneretePdf(reportDTO);

                var recipients = new List<string>
                {
                    decryptedEmail,
                    _reportSettings.RhEmail
                };

                string bodyHtml = $@"
                <p> {reportDTO.CollaboratorName}, </p>
                <p>Segue em anexo o seu relatório semanal consolidado.</p>
                <p>Total de horas: {reportDTO.TotalHours:F2}h</p>
                <p>Valor Total: CVE {reportDTO.TotalValue:F2}</p>
                <p>Atenciosamente,<br/>Equipa RH</p>";

                try
                {
                    await _emailService.SendEmailAsync(
                    recipients, "Relatório Semanal Consolidado", bodyHtml, pdfBytes,
                    $"Relatorio_{reportDTO.CollaboratorName}.pdf"
               );

                    _logger.LogInformation(
                        "Relatório gerado e enviado com sucesso para: {Recipients}",
                        string.Join(", ", recipients)

                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                    ex,
                    "Falha ao enviar relatório para: {Name} ({Email})",
                    reportDTO.CollaboratorName,
                    decryptedEmail
                );
                }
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