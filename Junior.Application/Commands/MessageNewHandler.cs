using MediatR;
using VkNet.Abstractions;

namespace Junior.Application.Commands;

public record MessageNewRequest : IRequest;
public class MessageNewHandler(IVkApi vkApi) 
    : IRequestHandler<MessageNewRequest>
{
    private readonly IVkApi vkApi = vkApi;
    public Task Handle(MessageNewRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
