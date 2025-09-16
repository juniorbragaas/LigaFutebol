using System.Collections.Generic;
using LigaFutebol.Core.Entities;

namespace LigaFutebol.Core.Services
{
    public interface IScheduleService
    {
        IEnumerable<Match> GenerateSchedule(IEnumerable<Team> teams);
    }
}
