using MediatR;
using Microsoft.Extensions.Logging;
using VkNet.Abstractions;
using VkNet.Model;

namespace Junior.Application.Commands;

public record MessageNewRequest(Message messageNew) : IRequest;
public class MessageNewHandler(IVkApi vkApi, ILogger<MessageNewHandler> logger) 
    : IRequestHandler<MessageNewRequest>
{
    private readonly IVkApi vkApi = vkApi;
    private readonly ILogger<MessageNewHandler> logger = logger;
    public Task Handle(MessageNewRequest request, CancellationToken cancellationToken)
    {
        logger.LogWarning($"Request 'MessageNewRequest' accepted for processing. {request.messageNew.Text}");
        return Task.CompletedTask;
    }
}
