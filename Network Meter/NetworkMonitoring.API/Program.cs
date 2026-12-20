
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddHealthChecks();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("Server-Timing");
    });
});

var app = builder.Build();


// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MY API V1");
    });
}

app.UseCors("AngularPolicy");
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();

    

    context.Response.OnStarting(() =>
    {
        stopwatch.Stop();

    context.Response.Headers["Server-Timing"] =
        $"app;dur={stopwatch.Elapsed.TotalMilliseconds:F1}";

    return Task.CompletedTask;
    });
    await next(context);
});


app.Map("/api/health",() =>
{
   // Thread.Sleep(2000);
    return Results.Ok(new
    {
        Status = "Healthy",
        TimeStamp = DateTime.UtcNow
    });
});

app.UseHttpsRedirection();

// Map controller routes
app.MapControllers();

// Weather forecast endpoint
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF =>
        32 + (int)(TemperatureC / 0.5556);
}
