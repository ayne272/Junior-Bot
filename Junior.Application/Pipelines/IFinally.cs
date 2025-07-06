namespace Junior.Application.Pipelines;

public interface IFinally<TContext>
{
    Task Finally(TContext context);
}
