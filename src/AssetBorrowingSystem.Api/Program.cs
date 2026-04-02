using AssetBorrowingSystem.Api.Extensions;
using AssetBorrowingSystem.Api.Middlewares;
using AssetBorrowingSystem.Application;
using AssetBorrowingSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add layers dependency injection
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS config
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseExceptionHandler(); // .NET 8/10 way instead of UseMiddleware

// Serve statically React UI
app.UseStaticFiles();

// Seed Database
await app.Services.SeedAsync();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();
