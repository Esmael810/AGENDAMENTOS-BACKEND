using AGENDAMENTOS.BACKEND.HOST;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AGENDAMENTOS.BACKEND.HOST.Workers;
using AGENDAMENTOS.BACKEND.APPLICATION.DependencyInjection;
using AGENDAMENTOS.BACKEND.INFRA.DependencyInjection;
using AGENDAMENTOS.BACKEND.INFRA.Security;
using AGENDAMENTOS.BACKEND.INFRA.EmailSenttings;
using AGENDAMENTOS.BACKEND.APPLICATION.Settings;
using AGENDAMENTOS.BACKEND.APPLICATION.Services.Security;


var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("AgendamentoConnection")!
?? throw new InvalidOperationException("AgendamentoConnection NÃO encontrada no appsettings.json!");


builder.Services.AddInfrastructure(connectionString);
builder.Services.AddApplication();

builder.Services.AddSingleton<IDataEncryptionService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var key = configuration["Encryption:Key"];

    return new DataEncryptionService(key);
});


builder.Services.AddHostedService<WeeklyReportScheduler>();

builder.Services.Configure<EmailSettings>(
builder.Configuration.GetSection("EmailSettings"));

builder.Services.Configure<ReportSettings>(
    builder.Configuration.GetSection("ReportSettings"));


var host = builder.Build();
host.Run();
