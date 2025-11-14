using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;

namespace AGENDAMENTOS.BACKEND.DOMAIN.HolidayCalculators
{
    public static class HolidayCalculator
    {
        public static DateTime CalculateEaster(int year)
        {
            int a = year % 19;
            int b = year / 100;
            int c = year % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;

            int month = (h + l - 7 * m + 114) / 31;
            int day = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(year, month, day);
        }

        public static List<Holiday> GenerateHolidaysForYear(int year, ref int startId)
        {
            var holidays = new List<Holiday>();
            var easterSunday = CalculateEaster(year);

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Terça-Feira de Carnaval", Date = easterSunday.AddDays(-47), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Quarta Feira de Cinzas", Date = easterSunday.AddDays(-46), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Sexta Feira Santa", Date = easterSunday.AddDays(-2), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Domingo de pascoa", Date = easterSunday, Type = HolidayType.Nacional });


            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Ano Novo", Date = new DateTime(year, 1, 1), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia da Democracia e da Liberdade", Date = new DateTime(year, 1, 13), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dias dos Heróis Nacionais", Date = new DateTime(year, 1, 20), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia dos Trabalhadores", Date = new DateTime(year, 5, 1), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia Mundial da Criança", Date = new DateTime(year, 6, 1), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia da Independência de Cabo Verde", Date = new DateTime(year, 7, 5), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia da Padroira Nacional/ Assunção de Nossa Senhora", Date = new DateTime(year, 8, 15), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia de Todos os Santos", Date = new DateTime(year, 11, 1), Type = HolidayType.Nacional });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Natal", Date = new DateTime(year, 12, 25), Type = HolidayType.Nacional });




            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia da ilha de Santo Antão", Date = new DateTime(year, 1, 17), Type = HolidayType.Municipal, MunicipalityId = 1 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do Município de Ribeira Grande", Date = new DateTime(year, 5, 7), Type = HolidayType.Municipal, MunicipalityId = 2 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de Paúl(e do padroeiro Santo António)", Date = new DateTime(year, 6, 13), Type = HolidayType.Municipal, MunicipalityId = 3 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de Porto Novo", Date = new DateTime(year, 9, 2), Type = HolidayType.Municipal, MunicipalityId = 1 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de São Vicente(e do padroeiro São Vicente)", Date = new DateTime(year, 1, 22), Type = HolidayType.Municipal, MunicipalityId = 4 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município do Tarrafal de São Nicolau", Date = new DateTime(year, 8, 2), Type = HolidayType.Municipal, MunicipalityId = 6 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município da Rebeira Brava(e do padroeiro São Nicolau)", Date = new DateTime(year, 12, 6), Type = HolidayType.Municipal, MunicipalityId = 5 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do Município (e da padroeira Nossa Senhora das Dores)", Date = new DateTime(year, 9, 15), Type = HolidayType.Municipal, MunicipalityId = 7 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do Município (e da padroeira Santa Isabel)", Date = new DateTime(year, 7, 4), Type = HolidayType.Municipal, MunicipalityId = 8 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do municipio do Maio", Date = new DateTime(year, 9, 8), Type = HolidayType.Municipal, MunicipalityId = 9 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do municipio de Tarrafal de Santiago(e do Santo padroeiro Santo Amaro)", Date = new DateTime(year, 1, 15), Type = HolidayType.Municipal, MunicipalityId = 18 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do muicipio da Ribeira Grande de Santiago", Date = new DateTime(year, 1, 31), Type = HolidayType.Municipal, MunicipalityId = 17 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do Municipio de São Domingos", Date = new DateTime(year, 3, 13), Type = HolidayType.Municipal, MunicipalityId = 12 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do Município de São Lourenço dos Órgãos", Date = new DateTime(year, 5, 9), Type = HolidayType.Municipal, MunicipalityId = 16 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município da praia", Date = new DateTime(year, 5, 19), Type = HolidayType.Municipal, MunicipalityId = 10 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de São Salvador do Mundo", Date = new DateTime(year, 7, 19), Type = HolidayType.Municipal, MunicipalityId = 13 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de Santa Cruz", Date = new DateTime(year, 7, 29), Type = HolidayType.Municipal, MunicipalityId = 11 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de São Miguel", Date = new DateTime(year, 9, 29), Type = HolidayType.Municipal, MunicipalityId = 14 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de Santa Catarina de Santiago", Date = new DateTime(year, 11, 25), Type = HolidayType.Municipal, MunicipalityId = 15 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de São Felipe(e do padroeiro São Felipe),", Date = new DateTime(year, 5, 1), Type = HolidayType.Municipal, MunicipalityId = 20 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município dos Mosteiros", Date = new DateTime(year, 8, 15), Type = HolidayType.Municipal, MunicipalityId = 19 });
            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "Dia do município de Santa Catarina do Fogo(e da padroeira de Santa Catarina),", Date = new DateTime(year, 11, 25), Type = HolidayType.Municipal, MunicipalityId = 21 });

            holidays.Add(new Holiday { Id = startId++, Year = year, HolidayName = "dia do município da Brava", Date = new DateTime(year, 6, 24), Type = HolidayType.Municipal, MunicipalityId = 22 });

            return holidays;
        }
    }

}