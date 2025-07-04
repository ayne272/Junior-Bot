using Junior.Application.Interfaces;
using MediatR;
using System.Threading.Channels;

namespace Junior.Infrastructure.Services;

public class DefaultBackgroundTaskQueue(int capacity) : IBackgroundTaskQueue
{
    private readonly Channel<IRequest> queue = Channel.CreateBounded<IRequest>(
        new BoundedChannelOptions(capacity) { FullMode = BoundedChannelFullMode.Wait }
        );

    public async ValueTask EnqueueAsync(IRequest workItem)
    {
        await queue.Writer.WriteAsync(workItem);
    }
    public async ValueTask<IRequest> DequeueAsync(CancellationToken cancellationToken)
    {
        return await queue.Reader.ReadAsync(cancellationToken);
    }
}
