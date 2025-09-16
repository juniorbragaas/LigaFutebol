using System;
using System.Linq;
using FluentAssertions;
using LigaFutebol.Core.Entities;
using LigaFutebol.Core.Services;
using Xunit;

public class ScheduleServiceTests
{
    [Fact]
    public void GenerateSchedule_EvenTeams_EachTeamPlaysOncePerRound()
    {
        var teams = Enumerable.Range(1, 6)
            .Select(i => new Team { Id = Guid.NewGuid(), Name = $"T{i}" })
            .ToList();

        var service = new ScheduleService();
        var matches = service.GenerateSchedule(teams).ToList();

        matches.Select(m => m.Round).Distinct().Count().Should().Be(5);

        foreach (var round in matches.Select(m => m.Round).Distinct())
        {
            var teamsThisRound = matches.Where(m => m.Round == round)
                .SelectMany(m => new[] { m.HomeTeamId, m.AwayTeamId })
                .ToList();
            teamsThisRound.Distinct().Count().Should().Be(6);
        }
    }

    [Fact]
    public void GenerateSchedule_AlternatesHomeAndAway()
    {
        var teams = Enumerable.Range(1, 6)
            .Select(i => new Team { Id = Guid.NewGuid(), Name = $"T{i}" })
            .ToList();

        var service = new ScheduleService();
        var matches = service.GenerateSchedule(teams).ToList();

        foreach (var team in teams)
        {
            var homeCount = matches.Count(m => m.HomeTeamId == team.Id);
            var awayCount = matches.Count(m => m.AwayTeamId == team.Id);

            homeCount.Should().BeInRange(2, 3);
            awayCount.Should().BeInRange(2, 3);
        }
    }
}
