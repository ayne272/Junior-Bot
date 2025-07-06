using Junior.Application.Pipelines;

namespace Junior.Infrastructure.Pipelines;

public class CommandParsingMiddleware : IMiddleware<MessageContext>
{
    public Task Run(MessageContext context, Func<Task> next, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

public class User
