using ChatQueue.Application.Services;
using ChatQueue.Domain.Entities;
using ChatQueue.Domain.Services;
using System.Collections.Concurrent;
namespace ChatQueue.Infrastructure.Services;

public class QueueCoordinatorService : IQueueCoordinatorService
{
    private readonly TeamService _teamService;
    private readonly CapacityCalculationService _capacityService;
    private readonly ConcurrentQueue<ChatSession> _mainQueue = new();
    private readonly ConcurrentQueue<ChatSession> _overflowQueue = new();

    public QueueCoordinatorService(TeamService teamService, CapacityCalculationService capacityService)
    {
        _teamService = teamService;
        _capacityService = capacityService;
    }

    public Task<EnqueueResult> TryEnqueueSession(ChatSession session)
    {
        var activeTeam = _teamService.GetActiveTeam();
        var capacity = _capacityService.CalculateTeamCapacity(activeTeam);
        var maxQueue = _capacityService.CalculateMaxQueueLength(capacity);

        if (_mainQueue.Count < maxQueue)
        {
            _mainQueue.Enqueue(session);
            return Task.FromResult(new EnqueueResult(true, "Queued"));
        }

        // Check overflow during office hours (8AM-6PM)
        if (DateTime.UtcNow.Hour >= 8 && DateTime.UtcNow.Hour < 18)
        {
            var overflowTeam = _teamService.GetOverflowTeam();
            var overflowCapacity = _capacityService.CalculateTeamCapacity(overflowTeam);
            var overflowMax = _capacityService.CalculateMaxQueueLength(overflowCapacity);

            if (_overflowQueue.Count < overflowMax)
            {
                session.IsInOverflow = true;
                _overflowQueue.Enqueue(session);
                return Task.FromResult(new EnqueueResult(true, "Queued in overflow"));
            }
        }

        session.Status = ChatSessionStatus.Refused;
        return Task.FromResult(new EnqueueResult(false, "Queue full"));
    }
}
