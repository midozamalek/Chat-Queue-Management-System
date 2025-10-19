using ChatQueue.Domain.Entities;

namespace ChatQueue.Application.Services;

public interface IQueueCoordinatorService
{
    Task<EnqueueResult> TryEnqueueSession(ChatSession session);
}

public record EnqueueResult(bool Success, string Message);