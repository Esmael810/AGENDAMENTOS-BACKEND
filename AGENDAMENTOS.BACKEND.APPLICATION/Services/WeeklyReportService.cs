using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.UseCases.WeeklyReports;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;
using FluentValidation;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public class WeeklyReportService //: IWeeklyReportService
    {
      /*  private readonly WeeklyReportUseCase _weeklyReportUseCase;
        private readonly IPdfGenerator _pdfGenerator;
        private readonly IEmailSender _emailSender;
        private ILogger<WeeklyReportService> _logger;

        public WeeklyReportService(WeeklyReportUseCase weeklyReportUseCase, IPdfGenerator pdfGenerator, IEmailSender emailSender, ILogger<RelatorioSemanalOrchestratorService> logger)
        {
            _weeklyReportUseCase = weeklyReportUseCase;
            _pdfGenerator = pdfGenerator;
            _emailSender = emailSender;
            _logger = logger;
        }
        public async Task GenerateAndRegisterReportsAsync()
        {
            _logger.LogInformation("Iniciando o processo de geraçao de relatorios semanais.");

            var dados = await _weeklyReportUseCase.ExecuteAsync();

            if (!dados.Any())
            {
                throw new BussinessException("Nenhum agendamento(turnos) encontrada na semana passada.");
            }
            foreach (var dado in dados)
            {
                if (string.IsNullOrWhiteSpace(dado.CollaboratorEmail))
                {
                    throw new BussinessException($"Colaborador {dado.CollaboratorName} não possui e-mail cadastrado.");
                }

                var pdfBytes = _pdfGenerator.Generate(dado);

                await _emailSender.SendReport(dado.CollaboratorEmail, pdfBytes, dado.CollaboratorName);

                _logger.LogInformation("Relatório gerado e enviado com sucesso para: {Nome}", dado.CollaboratorName);
            }
            _logger.LogInformation("Processo de relatorios semanais finalizado com sucesso.");

        }*/
    }
}