using ChatQueue.Application.Commands;
using ChatQueue.Application.Services;
using ChatQueue.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatQueue.Application.Handlers
{
    public class CreateChatSessionHandler : IRequestHandler<CreateChatSessionCommand, CreateChatSessionResult>
    {
        private readonly IQueueCoordinatorService _queueCoordinator;

        public CreateChatSessionHandler(IQueueCoordinatorService queueCoordinator)
        {
            _queueCoordinator = queueCoordinator;
        }

        public async Task<CreateChatSessionResult> Handle(CreateChatSessionCommand request, CancellationToken ct)
        {
            var session = new ChatSession { Status = ChatSessionStatus.Queued };
            var result = await _queueCoordinator.TryEnqueueSession(session);

            return result.Success
                ? new CreateChatSessionResult(true, session.SessionId, "OK")
                : new CreateChatSessionResult(false, null, result.Message);
        }
    }
}
