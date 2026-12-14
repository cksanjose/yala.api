using Serilog;
using yala.api.Endpoints;
using yala.api.Extensions;
using yala.api.Middleware;
using yala.core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<IOpenLibraryService>());

builder.Services.AddRequiredServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "yala API");
});
app.UseMiddleware<RequestContextMiddleware>();
app.UseHttpsRedirection();
app.UseCors();

app.AddLibraryEndpoints();

app.Run();
