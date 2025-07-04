using Junior.Application.Interfaces;
using Junior.Infrastructure.Persistence;
using Junior.Infrastructure.Persistence.Repositories;
using Junior.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using VkNet;
using VkNet.Abstractions;
using VkNet.Model;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;

services.AddControllers().AddNewtonsoftJson();
services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

services.AddScoped<IDatabase, Database>();
services.AddScoped<IUsersRepository, UsersRepository>();
services.AddScoped<IChatsRepository, ChatsRepository>();

services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IAssemblyMarker).Assembly));

services.AddSingleton<IVkApi>(sp =>{
    var api = new VkApi();
    api.Authorize(new ApiAuthParams(){ AccessToken = configuration["Vk:AccessToken"] });
    return api;
});

services.AddSingleton<IBackgroundTaskQueue>(sp => new DefaultBackgroundTaskQueue(100));
services.AddHostedService<QueuedHostedService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapControllers();
app.Run();
