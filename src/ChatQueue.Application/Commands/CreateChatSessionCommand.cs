using MediatR;

namespace ChatQueue.Application.Commands;

public record CreateChatSessionCommand(Guid UserId) : IRequest<CreateChatSessionResult>;

public record CreateChatSessionResult(bool Success, Guid? SessionId, string Message);