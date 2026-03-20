using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 1. Error-handling middleware first (Catches exceptions from all downstream middlewares/controllers)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication middleware next (Secures access to logging/controllers)
app.UseMiddleware<AuthenticationMiddleware>();

// 3. Logging middleware last (Logs after authentication is confirmed)
app.UseMiddleware<LoggingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
