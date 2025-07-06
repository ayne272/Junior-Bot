using Junior.Application.Pipelines;

namespace Junior.Infrastructure.Pipelines;

public class MessagePipeline(
    IEnumerable<IMiddleware<MessageContext>> middlewares
    ) : Pipeline<MessageContext>(middlewares)
{
}
