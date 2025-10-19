using ChatQueue.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatQueue.Domain.Services
{
    public class CapacityCalculationService
    {
        public int CalculateAgentCapacity(Agent agent)
        {
            if (agent == null) throw new ArgumentNullException(nameof(agent));
            return (int)(10 * agent.GetEfficiencyMultiplier());
        }

        public int CalculateTeamCapacity(Team team)
        {
            if (team == null) throw new ArgumentNullException(nameof(team));
            return team.Agents.Sum(CalculateAgentCapacity);
        }

        public int CalculateMaxQueueLength(int teamCapacity) => (int)(teamCapacity * 1.5);
    }
}
