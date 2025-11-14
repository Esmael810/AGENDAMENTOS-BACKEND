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

        public string Description { get; private set; } = string.Empty;
        //public int AvailabilityId { get; set; }
        // public Availability Availability { get; set; } = null!;
        public ICollection<SchedulingAvailability> SchedulingAvailabilities { get; private set; } = new List<SchedulingAvailability>();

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
            Start = availability.Date.Add(availability.StartTime);
            End = availability.Date.Add(availability.EndTime);
            CalculatedValue = calculatedValue;

            Description = availability.Description;

            SchedulingAvailabilities.Add(new SchedulingAvailability
            {
                Scheduling = this,
                Availability = availability
            });
        }

        public Scheduling(int collaboratorId, DateTime start, DateTime end, decimal calculatedValue)
        {
            if (calculatedValue <= 0)
            {
                throw new ArgumentException("O valor calculado deve ser maior que zero.");
            }

            CollaboratorId = collaboratorId;
            Start = start;
            End = end;
            CalculatedValue = calculatedValue;
        }



        /* public void Confirm(IEnumerable<Availability> availabilities, bool isAdmin)
         {
             if (!isAdmin)
             {
                 throw new UnauthorizedAccessException("Apenas o administrador");
             }
             if (Status == SchedulingsStatus.Cancelado)
             {
                 throw new InvalidOperationException("Não é possivel confirmar um agendamento que ja foi cancelado.");
             }
             foreach (var availability in availabilities)
             {
                 availability.AsUsed();
             }
             Status = SchedulingsStatus.Confirmado;
             // UpdateDate = DateTime.UtcNow;
         }*/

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

        public void Update(DateTime newStart)
        {
            Start = newStart;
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