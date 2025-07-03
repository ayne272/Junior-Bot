namespace Junior.Api.Controllers;

using MediatR;
using Microsoft.AspNetCore.Mvc;
using VkNet.Enums.StringEnums;
using VkNet.Model;


[ApiController]
[Route("api/callback")]
public class CallbackController(
    IConfiguration configuration, ILogger<CallbackController> logger, IMediator mediator
    ) : ControllerBase
{
    private readonly IConfiguration configuration = configuration;
    private readonly ILogger<CallbackController> logger = logger;
    //private readonly IMediator mediator = mediator;
    //TODO BackgroundService

    [HttpPost]
    public async Task<IActionResult> HandleUpdate([FromBody] GroupUpdate update)
    {
        switch (update)
        {
            case { Type.Value: GroupUpdateType.Confirmation }:
                return Ok("ok");

            case { Instance: MessageNew messageNew }:
                await mediator.Send(messageNew);
                break;

        }

        return Ok("ok");
    }
}
