using System.Threading;

namespace Junior.Application.Pipelines;

public class Pipeline<TContext>(
    IEnumerable<IMiddleware<TContext>> middlewares
    ) : IPipeline<TContext>
{
    private IEnumerable<IMiddleware<TContext>> Middlewares = middlewares.Reverse();
    private Func<Task> next = () => Task.CompletedTask;
    private Func<TContext, Task> @finally = (context) => Task.CompletedTask;

    public async Task Execute(TContext context, CancellationToken cancellationToken = default)
    {
        BuildChain(context, cancellationToken);

        try
        {
            await next();
        }
        finally
        {
            await @finally(context);
        }
    }

    public IPipeline<TContext> Add(IMiddleware<TContext> middleware)
    {
        Middlewares = Middlewares.Prepend(middleware);
        return this;
    }

    public IPipeline<TContext> Finally(IFinally<TContext> finallyMiddleware)
    {
        @finally = finallyMiddleware.Finally;
        return this;
    }
    public IPipeline<TContext> Finally(Func<TContext, Task> finallyMiddleware)
    {
        @finally = finallyMiddleware;
        return this;
    }

    private void BuildChain(TContext context, CancellationToken cancellationToken)
    {
        foreach (var middleware in Middlewares)
        {
            var nextInChain = next;
            next = async () => {
                cancellationToken.ThrowIfCancellationRequested();
                await middleware.Run(context, nextInChain, cancellationToken);
            };
        }
    }
}
