namespace Junior.Application.Pipelines;

public interface IMiddleware<in TContext>
{
    Task Run(TContext context, Func<Task> next, CancellationToken cancellationToken = default);
}
