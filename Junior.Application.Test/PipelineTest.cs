using FluentAssertions;
using Junior.Application.Pipelines;
using Junior.Application.Pipelines.Context;
using Moq;

namespace Junior.Application.Test
{
    public record TestContext(List<string> Steps);
    public class PipelineTest
    {
        [Fact]
        public async Task Execute_WhenAllMiddlewaresCallNext_Should_ExecuteAllInCorrectOrder()
        {
            var context = new TestContext(new List<string>());

            var mockMiddleware1 = new Mock<IMiddleware<TestContext>>();
            mockMiddleware1.Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Callback<TestContext, Func<Task>, CancellationToken>((ctx, next, _) =>
                {
                    ctx.Steps.Add("Middleware1_Start");
                    next();
                    ctx.Steps.Add("Middleware1_End");
                });

            var mockMiddleware2 = new Mock<IMiddleware<TestContext>>();
            mockMiddleware2.Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Callback<TestContext, Func<Task>, CancellationToken>((ctx, next, _) =>
                {
                    ctx.Steps.Add("Middleware2_Start");
                    next();
                    ctx.Steps.Add("Middleware2_End");
                });

            var pipeline = new Pipeline<TestContext>([mockMiddleware1.Object, mockMiddleware2.Object]);

            await pipeline.Execute(context);

            var expectedOrder = new List<string>
            {
                "Middleware1_Start",
                "Middleware2_Start",
                "Middleware2_End",
                "Middleware1_End"
            };

            context.Steps.Should().Equal(expectedOrder);
        }

        [Fact]
        public async Task Execute_WhenMiddlewareDoesNotCallNext_Should_TerminatePipeline()
        {
            var context = new TestContext(new List<string>());

            var mockMiddleware1 = new Mock<IMiddleware<TestContext>>();
            mockMiddleware1.Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Callback<TestContext, Func<Task>, CancellationToken>((ctx, _, _) =>
                {
                    ctx.Steps.Add("TerminatingMiddleware");
                });
            var mockMiddleware2 = new Mock<IMiddleware<TestContext>>();

            var pipeline = new Pipeline<TestContext>([mockMiddleware1.Object, mockMiddleware2.Object]);

            await pipeline.Execute(context, CancellationToken.None);

            context.Steps.Should().HaveCount(1);
            context.Steps.Should().Contain("TerminatingMiddleware");

            mockMiddleware2.Verify(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Execute_WhenPipelineCompletes_Should_ExecuteFinallyAction()
        {
            bool finallyWasCalled = false;
            var mockMiddleware = new Mock<IMiddleware<TestContext>>();

            mockMiddleware
                .Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Returns<TestContext, Func<Task>, CancellationToken>((_, next, _) => next());

            var pipeline = new Pipeline<TestContext>([mockMiddleware.Object]);
            pipeline.Finally((context) =>
            {
                finallyWasCalled = true;
                return Task.CompletedTask;
            });

            await pipeline.Execute(new TestContext(new List<string>()));

            finallyWasCalled.Should().BeTrue();
        }

        [Fact]
        public async Task Execute_WhenPipelineIsTerminated_Should_StillExecuteFinallyAction()
        {
            var context = new TestContext(new List<string>());
            bool finallyWasCalled = false;

            var terminatingMiddleware = new Mock<IMiddleware<TestContext>>();

            terminatingMiddleware
               .Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
               .Callback<TestContext, Func<Task>, CancellationToken>((ctx, _, _) =>
               {
                   ctx.Steps.Add("TerminatingMiddleware");
               });

            var pipeline = new Pipeline<TestContext>([terminatingMiddleware.Object])
                .Finally((context) =>
                {
                    finallyWasCalled = true;
                    return Task.CompletedTask;
                });

            await pipeline.Execute(context, CancellationToken.None);

            finallyWasCalled.Should().BeTrue();

            context.Steps.Should().HaveCount(1);
            context.Steps.Should().Contain("TerminatingMiddleware");
        }

        [Fact]
        public async Task Execute_WhenAddedMiddleware_Should_ExecuteAllInCorrectOrder()
        {
            var context = new TestContext(new List<string>());

            var mockMiddleware1 = new Mock<IMiddleware<TestContext>>();
            mockMiddleware1.Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Callback<TestContext, Func<Task>, CancellationToken>((ctx, next, _) =>
                {
                    ctx.Steps.Add("Middleware1");
                    next.Invoke().Wait();
                });

            var mockMiddleware2 = new Mock<IMiddleware<TestContext>>();
            mockMiddleware2.Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Callback<TestContext, Func<Task>, CancellationToken>((ctx, next, _) =>
                {
                    ctx.Steps.Add("Middleware2");
                    next.Invoke().Wait();
                });

            var mockMiddleware3 = new Mock<IMiddleware<TestContext>>();
            mockMiddleware3.Setup(m => m.Run(It.IsAny<TestContext>(), It.IsAny<Func<Task>>(), default))
                .Callback<TestContext, Func<Task>, CancellationToken>((ctx, next, _) =>
                {
                    ctx.Steps.Add("Middleware3");
                    next.Invoke().Wait();
                });

            var pipeline = new Pipeline<TestContext>([mockMiddleware1.Object, mockMiddleware2.Object]);

            await pipeline
                .Add(mockMiddleware3.Object)
                .Execute(context);

            var expectedOrder = new List<string>
            {
                "Middleware1",
                "Middleware2",
                "Middleware3"
            };

            context.Steps.Should().Equal(expectedOrder);
        }
    }
}