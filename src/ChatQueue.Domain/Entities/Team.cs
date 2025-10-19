using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatQueue.Domain.Entities
{
    public class Team
    {
        public string Id { get; set; } = string.Empty;
        public List<Agent> Agents { get; set; } = new();

        public int CalculateCapacity() =>
            (int)Agents.Sum(a => 10 * a.GetEfficiencyMultiplier());

        public int MaxQueueLength => (int)(CalculateCapacity() * 1.5);
    }
}
