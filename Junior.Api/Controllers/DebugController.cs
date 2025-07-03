using Junior.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Junior.Api.Controllers;

[ApiController]
[Route("api/debug")]
public class DebugController(
    IConfiguration configuration, IDatabase database, ILogger<DebugController> logger
    ) : ControllerBase
{
    private readonly IConfiguration configuration = configuration;
    private readonly ILogger<DebugController> logger = logger;
    private readonly IDatabase database = database;
}