using ChatQueue.Domain.Entities;

namespace ChatQueue.Infrastructure.Services;

public class TeamService
{
    private readonly Dictionary<string, Team> _teams = new();
    private readonly Dictionary<string, Queue<Agent>> _roundRobinQueues = new();

    public TeamService()
    {
        InitializeTeams();
    }

    private void InitializeTeams()
    {
        // Team A: 1x team lead, 2x mid-level, 1x junior
        _teams["TeamA"] = new Team
        {
            Id = "TeamA",
            Agents = new()
            {
                new() { Name = "TL1", Seniority = Seniority.TeamLead },
                new() { Name = "Mid1", Seniority = Seniority.MidLevel },
                new() { Name = "Mid2", Seniority = Seniority.MidLevel },
                new() { Name = "Jun1", Seniority = Seniority.Junior }
            }
        };

        // Team B: 1x senior, 1x mid-level, 2x junior
        _teams["TeamB"] = new Team
        {
            Id = "TeamB",
            Agents = new()
            {
                new() { Name = "Sen1", Seniority = Seniority.Senior },
                new() { Name = "Mid3", Seniority = Seniority.MidLevel },
                new() { Name = "Jun2", Seniority = Seniority.Junior },
                new() { Name = "Jun3", Seniority = Seniority.Junior }
            }
        };

        // Team C: 2x mid-level (night shift)
        _teams["TeamC"] = new Team
        {
            Id = "TeamC",
            Agents = new()
            {
                new() { Name = "Mid4", Seniority = Seniority.MidLevel },
                new() { Name = "Mid5", Seniority = Seniority.MidLevel }
            }
        };

        // Overflow: 6x junior
        _teams["Overflow"] = new Team
        {
            Id = "Overflow",
            Agents = Enumerable.Range(1, 6)
                .Select(i => new Agent { Name = $"OvJun{i}", Seniority = Seniority.Junior })
                .ToList()
        };

        // Initialize round-robin (junior first)
        foreach (var team in _teams.Values)
        {
            var sorted = team.Agents.OrderBy(a => a.Seniority).ToList();
            _roundRobinQueues[team.Id] = new Queue<Agent>(sorted);
        }
    }

    public Team GetActiveTeam()
    {
        var hour = DateTime.UtcNow.Hour;
        return hour switch
        {
            >= 0 and < 8 => _teams["TeamC"],
            >= 8 and < 16 => _teams["TeamA"],
            >= 16 and < 24 => _teams["TeamB"],
            _ => _teams["TeamA"]
        };
    }

    public Team GetOverflowTeam() => _teams["Overflow"];

    public Agent? GetNextAgentRoundRobin(Team team)
    {
        var queue = _roundRobinQueues[team.Id];
        var attempts = 0;

        while (attempts < queue.Count)
        {
            var agent = queue.Dequeue();
            queue.Enqueue(agent);

            if (agent.IsAvailable)
            {
                agent.CurrentChatCount++;
                return agent;
            }
            attempts++;
        }
        return null;
    }
}
