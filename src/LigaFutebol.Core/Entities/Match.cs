using System;

namespace LigaFutebol.Core.Entities
{
    public enum MatchStatus { Scheduled = 0, Played = 1 }

    public class Match
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int Round { get; set; }
        public Guid HomeTeamId { get; set; }
        public Guid AwayTeamId { get; set; }
        public int? HomeTeamGoals { get; set; }
        public int? AwayTeamGoals { get; set; }
        public DateTime? Date { get; set; }
        public string? Location { get; set; }
        public MatchStatus Status { get; set; } = MatchStatus.Scheduled;
    }
}
