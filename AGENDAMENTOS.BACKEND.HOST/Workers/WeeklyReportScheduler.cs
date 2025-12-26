using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;


namespace AGENDAMENTOS.BACKEND.HOST.Workers
{
    public class WeeklyReportScheduler : BackgroundService
    {
        private readonly ILogger<WeeklyReportScheduler> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer? _timer;

        private const int TargetHour = 23;
        private const int TargetMinute = 59;
        private const DayOfWeek TargetDay = DayOfWeek.Sunday;

        public WeeklyReportScheduler(
            ILogger<WeeklyReportScheduler> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {      
            _logger.LogInformation("WeeklyReportScheduler iniciado. Agendando para toda final de semana (Domingo 23:59h).");
            ScheduleNextRun();
            return Task.CompletedTask;

        }

        private void ScheduleNextRun()
        {
            DateTime now = DateTime.Now;
            DateTime nextRun = now.Date;

            do
            {
                nextRun = nextRun.AddDays(1);
            }
            while (nextRun.DayOfWeek != TargetDay);
            nextRun = nextRun.AddHours(TargetHour).AddMinutes(TargetMinute);

            if (nextRun <= now)
            {
                nextRun = nextRun.AddDays(7);
            }
            TimeSpan timeUntilNextRun = nextRun - now;
            _timer?.Dispose();

            _timer = new Timer(
               DoWork,
               null,
               timeUntilNextRun,
               TimeSpan.FromDays(7));

            _logger.LogInformation("Próximo agendamento: {NextRun} (em aproximadamente {TimeUntilNextRun} horas)",
            nextRun.ToString("yyyy-MM-dd HH:mm:ss"), timeUntilNextRun.TotalHours);
        }

        private async void DoWork(object? state)
        {
            _logger.LogInformation("Execução do relatório semanal iniciada");

            using (var scope = _serviceProvider.CreateScope())
            {
                var reportService = scope.ServiceProvider.GetRequiredService<IWeeklyReportService>();

                try
                {
                    await reportService.GenerateAndRegisterReportsAsync();
                    _logger.LogInformation("Relatório semanal concluído com sucesso.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro durante a execução do relatório semanal.");
                }
            }
        }
        public override Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("WeeklyReportScheduler está parando.");
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
    }
}