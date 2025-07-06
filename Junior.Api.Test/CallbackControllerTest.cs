using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using System.Net;
using FluentAssertions;
using Moq;
using VkNet.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Junior.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace Junior.Api.Test
{
    public class CallbackControllerTest : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient client;

        private Mock<IVkApi> vkApiMock = new();

        public CallbackControllerTest(WebApplicationFactory<Program> factory)
        {
            client = factory
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureTestServices(services =>
                    {
                        var configuration = services.BuildServiceProvider().GetRequiredService<IConfiguration>();

                        var dbContextDescriptor = services.SingleOrDefault(
                             d => d.ServiceType ==
                            typeof(IDbContextOptionsConfiguration<ApplicationDbContext>));

                        if (dbContextDescriptor != null)
                        {
                            services.Remove(dbContextDescriptor);
                        }

                        services.AddDbContext<ApplicationDbContext>(options =>
                        {
                            options.UseSqlite(configuration.GetConnectionString("DefaultConnection"));
                        });

                        var vkApiDescriptor = services.SingleOrDefault(d =>
                        d.ServiceType == typeof(IVkApi));

                        if (vkApiDescriptor != null)
                        {
                            services.Remove(vkApiDescriptor);
                        }

                        services.AddSingleton(vkApiMock.Object);

                        var sp = services.BuildServiceProvider();
                    });

                    builder.UseEnvironment("Testing");
                })
                .CreateClient();
        }

        [Fact]
        public async Task HandleUpdate_WhenConfirmationRequest_Should_ReturnConfirmationCode()
        {
            var requestBody = new { type = "confirmation", group_id = 1 };

            var response = await client.PostAsJsonAsync("/api/callback", requestBody);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Be("test_confirmation_code");
        }

        [Fact]
        public async Task HandleUpdate_WhenNewMessage_Should_ReturnOk()
        {
            var requestBody = new
            {
                type = "message_new",
                secret = "your_secret_key",
                @object = new
                {
                    message = new
                    {
                        id = 123,
                        from_id = 456,
                        text = "/start"
                    }
                }
            };

            var response = await client.PostAsJsonAsync("/api/callback", requestBody);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var responseString = await response.Content.ReadAsStringAsync();
            responseString.Should().Be("ok");
        }
    }
}