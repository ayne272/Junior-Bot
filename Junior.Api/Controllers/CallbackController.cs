namespace Junior.Api.Controllers;

using Junior.Application.Commands;
using Junior.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using VkNet.Enums.StringEnums;
using VkNet.Model;
using VkNet.Utils;

[ApiController]
[Route("api/callback")]
public class CallbackController(
    IConfiguration configuration, ILogger<CallbackController> logger, IBackgroundTaskQueue taskQueue
    ) : ControllerBase
{
    private readonly IConfiguration configuration = configuration;
    private readonly ILogger<CallbackController> logger = logger;
    private readonly IBackgroundTaskQueue taskQueue = taskQueue;

    [HttpPost]
    public async Task<IActionResult> HandleUpdate([FromBody] GroupUpdate update)
    {
        switch (update)
        {
            case { Type.Value: GroupUpdateType.Confirmation }:
                return Ok(configuration["Vk:ConfirmationCode"]);

            case { Instance: MessageNew messageNew }:
                await taskQueue.EnqueueAsync(new MessageNewRequest(messageNew.Message));
                break;
        }

        return Ok("ok");
    }
}
