using MediatR;

namespace Junior.Application.Interfaces;

public interface IBackgroundTaskQueue
{
    ValueTask EnqueueAsync(IRequest workItem);
    ValueTask<IRequest> DequeueAsync(CancellationToken cancellationToken);
}
