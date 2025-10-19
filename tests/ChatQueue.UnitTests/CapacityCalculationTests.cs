using ChatQueue.Domain.Entities;
using ChatQueue.Domain.Services;
using Xunit;

namespace ChatQueue.UnitTests;

public class CapacityCalculationTests
{
    private readonly CapacityCalculationService _sut = new();

    [Fact]
    public void Junior_Agent_Has_Capacity_4()
    {
        var agent = new Agent { Seniority = Seniority.Junior };
        Assert.Equal(4, _sut.CalculateAgentCapacity(agent));
    }

    [Fact]
    public void MidLevel_Agent_Has_Capacity_6()
    {
        var agent = new Agent { Seniority = Seniority.MidLevel };
        Assert.Equal(6, _sut.CalculateAgentCapacity(agent));
    }

    [Fact]
    public void Senior_Agent_Has_Capacity_8()
    {
        var agent = new Agent { Seniority = Seniority.Senior };
        Assert.Equal(8, _sut.CalculateAgentCapacity(agent));
    }

    [Fact]
    public void TeamLead_Agent_Has_Capacity_5()
    {
        var agent = new Agent { Seniority = Seniority.TeamLead };
        Assert.Equal(5, _sut.CalculateAgentCapacity(agent));
    }

    [Fact]
    public void TeamA_Total_Capacity_Is_21()
    {
        var team = new Team
        {
            Agents = new()
            {
                new() { Seniority = Seniority.TeamLead },  // 5
                new() { Seniority = Seniority.MidLevel },  // 6
                new() { Seniority = Seniority.MidLevel },  // 6
                new() { Seniority = Seniority.Junior }     // 4
            }
        };
        Assert.Equal(21, _sut.CalculateTeamCapacity(team));
    }

    [Fact]
    public void TeamA_MaxQueue_Is_31()
    {
        Assert.Equal(31, _sut.CalculateMaxQueueLength(21));
    }
}
