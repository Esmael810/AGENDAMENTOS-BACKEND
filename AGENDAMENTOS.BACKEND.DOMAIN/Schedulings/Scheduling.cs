using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Availabilities;
using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Exceptions;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Schedulings
{
    public class Scheduling
    {
        public int Id { get; set; }
        public DateTime CreationDate { get; private set; } = DateTime.UtcNow;
        public DateTime UpdateDate { get; private set; } = DateTime.UtcNow;
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }
        public decimal CalculatedValue { get; private set; }
        public SchedulingsStatus Status { get; private set; } = SchedulingsStatus.CONFIRMADO;
        public int CollaboratorId { get; private set; }
        public Collaborator Collaborator { get; private set; } = null!;

        public string Description { get; set; } = string.Empty;

        public ICollection<SchedulingAvailability> SchedulingAvailabilities { get; private set; } = new List<SchedulingAvailability>();

        public decimal Sub15DayValue { get; set; } = 0.0m;
        public decimal Sub20NightValue { get; set; } = 0.0m;
        public decimal Holiday200DayTimeValue { get; set; } = 0.0m;
        public decimal Holiday220NightValue{ get; set; } = 0.0m;

        protected Scheduling() { }

        public Scheduling(Availability availability, decimal calculatedValue)
        {
            if (availability == null)
            {
                throw new ArgumentNullException(nameof(availability));

            }

            if (availability.Status != AvailabilityStatus.CONFIRMADO)
            {
                throw new InvalidOperationException("A disponibilidade deve estar confirmada para criar um agendamento.");
            }
            CollaboratorId = availability.CollaboratorId;
            /*Start = availability.Date.Add(availability.StartTime);
            End = availability.Date.Add(availability.EndTime);*/

            Start = availability.Date.Add(availability.StartTime);


            var schedulingEnd = availability.Date.Add(availability.EndTime);

            if (availability.EndTime < availability.StartTime)
            {
                End = schedulingEnd.AddDays(1);
            }
            else
            {
                End = schedulingEnd;
            }


            CalculatedValue = calculatedValue;
            Status = SchedulingsStatus.CONFIRMADO;
            Description = availability.Description;

            SchedulingAvailabilities.Add(new SchedulingAvailability
            {
                Scheduling = this,
                Availability = availability,
                AvailabilityId = availability.Id
            });
        }

        public Scheduling(int collaboratorId, DateTime start, DateTime end, decimal calculatedValue, string description, List<Availability> availabilities)
        {

            if (availabilities == null || !availabilities.Any())
            {
                throw new BussinessException("Uma lista de disponibilidades confirmadas e necessária para criaar uma agendamento.");
            }
            CollaboratorId = collaboratorId;
            Start = start;
            End = end;
            Description = description;
            CalculatedValue = calculatedValue;
            Status = SchedulingsStatus.CONFIRMADO;

            foreach (var availability in availabilities)
            {
                if (availability.Status != AvailabilityStatus.CONFIRMADO)
                {
                    throw new BussinessException($"A disponibilidade {availability.Id} deve estar confirmada para ser incluida no Agendamento");
                }
                SchedulingAvailabilities.Add(new SchedulingAvailability
                {
                    Scheduling = this,
                    Availability = availability,
                    AvailabilityId = availability.Id
                });
            }
        }


        public void Cancel(IEnumerable<Availability> availabilities, bool isAdmin)
        {
            if (!isAdmin)
            {
                throw new UnauthorizedAccessException("Apenas os administradores podem cancelar o agendamento");
            }
            if (Status == SchedulingsStatus.CANCELADO)
            {
                throw new InvalidOperationException("O agendamento ja está cancelado.");
            }
            foreach (var avalability in availabilities)
            {
                avalability.Cancel();
            }

            Status = SchedulingsStatus.CANCELADO;
            //UpdateDate = DateTime.UtcNow;
        }

        public void Update(DateTime newStart, DateTime newEnd, int newCollaboratorId, decimal recalculatedValue)
        {
            if (newEnd <= newStart)
            {
                throw new BussinessException("A hora de fim deve ser posterior à hora de inicio.");
            }
            CollaboratorId = newCollaboratorId;
            Start = newStart;
            End = newEnd;
            CalculatedValue = recalculatedValue;
            UpdateDate = DateTime.Now;
        }

        public void UpdateValue(decimal finalValue)
        {
            if (finalValue <= 0)
            {
                throw new BussinessException("O valor Calculado Deve ser maior que 0");
            }

            if (Status == SchedulingsStatus.CANCELADO)
            {
                throw new BussinessException("Não é possivel calcular o valor para um agendamento cancelado.");
            }
            CalculatedValue = finalValue;
            UpdateDate = DateTime.UtcNow;
        }
        public void MarkAsCompleted()
        {
            if (Status == SchedulingsStatus.CANCELADO)
            {
                throw new BussinessException("Não é possivel finalizar um Agendamento cancelado,");
            }

            if (CalculatedValue <= 0)
            {
                throw new BussinessException("Não e possivel finilizar um agendamento sem um valor Calculaldo");
            }

            Status = SchedulingsStatus.CONCLUIDO;
            UpdateDate = DateTime.UtcNow;

        }

    }
}