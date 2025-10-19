using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatQueue.Domain.Entities
{
    public class ChatSession
    {
        public Guid SessionId { get; set; } = Guid.NewGuid();
        public Guid? AssignedAgentId { get; set; }
        public ChatSessionStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastPollAt { get; set; } = DateTime.UtcNow;
        public int MissedPolls { get; set; }
        public bool IsInOverflow { get; set; }
    }

    public enum ChatSessionStatus { Queued, Assigned, Active, Inactive, Completed, Refused }

}
