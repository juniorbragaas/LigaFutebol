using System;
using System.Collections.Generic;
using System.Linq;
using LigaFutebol.Core.Entities;

namespace LigaFutebol.Core.Services
{
    public class ScheduleService : IScheduleService
    {
        public IEnumerable<Match> GenerateSchedule(IEnumerable<Team> teams)
        {
            var list = teams.ToList();
            var isOdd = list.Count % 2 == 1;
            if (isOdd)
            {
                list.Add(new Team { Id = Guid.Empty, Name = "Folga" });
            }

            int n = list.Count;
            var rounds = new List<Match>();
            var working = list.ToList();

            for (int round = 0; round < n - 1; round++)
            {
                for (int i = 0; i < n / 2; i++)
                {
                    var home = working[i];
                    var away = working[n - 1 - i];

                    if (home.Name == "Folga" || away.Name == "Folga")
                        continue;

                    // Alternar mandos de campo para balancear
                    bool invert = (round % 2 == 1 && i % 2 == 0) || (round % 2 == 0 && i % 2 == 1);
                    if (invert)
                    {
                        var temp = home;
                        home = away;
                        away = temp;
                    }

                    rounds.Add(new Match
                    {
                        Round = round + 1,
                        HomeTeamId = home.Id,
                        AwayTeamId = away.Id,
                        Date = DateTime.Now,
                        AwayTeamGoals = 0,
                        HomeTeamGoals = 0
                    });
                }
                // rotate
                var last = working.Last();
                working.RemoveAt(working.Count - 1);
                working.Insert(1, last);
            }

            return rounds;
        }
    }
}
