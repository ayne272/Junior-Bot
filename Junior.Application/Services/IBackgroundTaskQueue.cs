using MediatR;

namespace Junior.Application.Services;

public interface IBackgroundTaskQueue
{
    ValueTask EnqueueAsync(IRequest workItem);
    ValueTask<IRequest> DequeueAsync(CancellationToken cancellationToken);
}
