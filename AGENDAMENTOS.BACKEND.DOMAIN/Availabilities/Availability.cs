using AGENDAMENTOS.BACKEND.DOMAIN.Collaborators;
using AGENDAMENTOS.BACKEND.DOMAIN.Enums;
using AGENDAMENTOS.BACKEND.DOMAIN.Schedulings;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Availabilities
{
    public class Availability
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailability { get; set; }
        public AvailabilityStatus Status { get; set; }
        public int CollaboratorId { get; set; }
        public Collaborator Collaborator { get; set; } = null!;
        public ICollection<SchedulingAvailability> SchedulingAvailabilities { get; set; } = new List<SchedulingAvailability>();
        public string Description { get; set; } = string.Empty;

        protected Availability() { }

        public Availability(int collaboratorId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            CollaboratorId = collaboratorId;
            Date = date.Date;
            StartTime = startTime;
            EndTime = endTime;
            IsAvailability = true;
            Status = AvailabilityStatus.PENDENTE;
        }
        public void AsUsed()
        {
            IsAvailability = false;
            Status = AvailabilityStatus.CONFIRMADO;
        }

        public void Cancel ()
        {
            IsAvailability = false;
            Status = AvailabilityStatus.CANCELADO;
        }

    }
}