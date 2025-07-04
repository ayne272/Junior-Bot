using Junior.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Junior.Infrastructure.Services;

public class QueuedHostedService(
    IBackgroundTaskQueue taskQueue, IMediator mediator, ILogger<QueuedHostedService> logger
    ) : BackgroundService
{
    private readonly IBackgroundTaskQueue taskQueue = taskQueue;
    private readonly IMediator mediator = mediator;
    private readonly ILogger<QueuedHostedService> logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var request = await taskQueue.DequeueAsync(stoppingToken);
                await mediator.Send(request, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError($"QueueHostedServiceError while processing the task. Exception message: {ex.Message}");
            }
        }
    }
}
