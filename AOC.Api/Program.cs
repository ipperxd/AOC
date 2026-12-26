using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using AOC.Api.Services;
using AOC.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Register Repository Pattern service - abstracts data file access
builder.Services.AddSingleton<IPuzzleDataRepository, PuzzleDataRepository>();

// Register Factory Pattern service - discovers IAocFacade strategies via assembly scanning
builder.Services.AddSingleton<IAocFacadeFactory, AocFacadeFactory>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// Enable Swagger/Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AOC API V1");
    c.RoutePrefix = "swagger";
});

app.Run();
