using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Subcatalog.Application;
using Subcatalog.Infrastructure;
using Subcatalog.Infrastructure.Persistence;
using SubcatalogWebApi.Middleware;

var envFile = new[]
{
    Path.Combine(Directory.GetCurrentDirectory(), ".env"),
    Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "../../../.env"))
}.FirstOrDefault(File.Exists);

if (envFile is not null)
    Env.Load(envFile);

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddApplication().AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<SubcatalogDbContext>().Database.MigrateAsync();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

app.UseExceptionHandler();

app.MapControllers();
app.Run();
