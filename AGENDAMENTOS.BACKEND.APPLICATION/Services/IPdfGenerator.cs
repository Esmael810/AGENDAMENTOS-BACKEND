using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Services
{
    public interface IPdfGenerator
    {
       Task<byte[] > GeneretePdf(WeeklyReportDTO reportDTO);
    }
}