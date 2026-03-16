using System.Text.Json;
using AbcPharmacy.Infrastructure.DependencyInjection;
using AbcPharmacy.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var jsonFilePath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "pharmacy-data.json");

builder.Services.AddInfrastructure(jsonFilePath);
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ABC Pharmacy API",
        Version = "v1",
        Description = "API for managing medicines and medicine sale records."
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerPathFeature>();
        var problem = Results.Problem(
            title: "Request failed",
            detail: feature?.Error.Message,
            statusCode: StatusCodes.Status400BadRequest);

        await problem.ExecuteAsync(context);
    });
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
    var store = scope.ServiceProvider.GetRequiredService<JsonPharmacyStore>();
    await store.SeedAsync(dbContext, CancellationToken.None);
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ABC Pharmacy API v1");
    options.RoutePrefix = "swagger";
});

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
