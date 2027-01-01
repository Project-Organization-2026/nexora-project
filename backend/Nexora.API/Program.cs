using dotenv.net;
using Nexora.API.Extensions;
using Serilog;

DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddLocalEnvironmentVariables();

builder.Services.AddCustomServices(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
