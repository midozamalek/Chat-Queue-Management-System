using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatQueue.Domain.Entities
{
    public class Agent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public Seniority Seniority { get; set; }
        public int CurrentChatCount { get; set; }
        public bool IsAcceptingNewChats { get; set; } = true;

        public int MaxConcurrentChats => (int)(10 * GetEfficiencyMultiplier());
        public bool IsAvailable => CurrentChatCount < MaxConcurrentChats && IsAcceptingNewChats;

        public double GetEfficiencyMultiplier() => Seniority switch
        {
            Seniority.Junior => 0.4,
            Seniority.MidLevel => 0.6,
            Seniority.Senior => 0.8,
            Seniority.TeamLead => 0.5,
            _ => 0.4
        };
    }

    public enum Seniority { Junior, MidLevel, Senior, TeamLead }
}
