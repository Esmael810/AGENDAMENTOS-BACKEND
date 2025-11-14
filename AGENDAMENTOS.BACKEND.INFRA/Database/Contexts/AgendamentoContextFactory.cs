using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;

namespace AGENDAMENTOS.BACKEND.INFRA.Database.Contexts
{
    public class AgendamentoContextFactory : IDesignTimeDbContextFactory<AgendamentoContext>
    {
        public AgendamentoContext CreateDbContext(string[] args)
        {

            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "../AGENDAMENTOS.BACKEND.API");

            var configurations = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

            var connectionString = configurations.GetConnectionString("AgendamentoConnection");

            var optionsBuilder = new DbContextOptionsBuilder<AgendamentoContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new AgendamentoContext(optionsBuilder.Options);
        }
    }
}