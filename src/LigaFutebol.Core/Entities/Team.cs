using System;

namespace LigaFutebol.Core.Entities
{
    public class Team
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string? City { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
