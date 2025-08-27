using Declaration.Domain.Enums;

namespace Declaration.Domain.Events
{
    public class DeclarationCreatedEvent
    {
        public int DeclarationId { get; set; }
        public int PersonId { get; set; }
        public int LineId { get; set; }
        public string ProblemName { get; set; } = string.Empty;
        public string TeamLeader { get; set; } = string.Empty;
        public TimeOnly? StartDateTime { get; set; }
        public NotificationPriority Priority { get; set; }
        public DateTime CreatedAt { get; set; }

        public DeclarationCreatedEvent(int declarationId, int personId, int lineId,
            string problemName, string teamLeader, TimeOnly? startDateTime, NotificationPriority priority)
        {
            DeclarationId = declarationId;
            PersonId = personId;
            LineId = lineId;
            ProblemName = problemName;
            TeamLeader = teamLeader;
            StartDateTime = startDateTime;
            Priority = priority;
            CreatedAt = DateTime.UtcNow;
        }
    }

    public class DeclarationResolvedEvent
    {
        public int DeclarationId { get; set; }
        public string ResolvedBy { get; set; } = string.Empty;
        public DateTime ResolvedAt { get; set; }
        public string Resolution { get; set; } = string.Empty;

        public DeclarationResolvedEvent(int declarationId, string resolvedBy, string resolution)
        {
            DeclarationId = declarationId;
            ResolvedBy = resolvedBy;
            Resolution = resolution;
            ResolvedAt = DateTime.UtcNow;
        }
    }
}
