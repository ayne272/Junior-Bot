namespace Junior.Application.Pipelines;
public interface IPipeline<TContext>
{
    Task Execute(TContext context, CancellationToken cancellationToken = default);
    IPipeline<TContext> Add(IMiddleware<TContext> middleware);
    IPipeline<TContext> Finally(IFinally<TContext> finallyMiddleware);
    IPipeline<TContext> Finally(Func<TContext, Task> finallyMiddleware);
}
