
using PortfolioApp.Services;

var builder = WebApplication.CreateBuilder(args);
// הוספת ה-Namespace של הפרויקט השני כדי שהקוד יזהה את ה-Service
builder.Services.AddMemoryCache();
// 1. קישור הגדרות ה-Secrets למחלקת ה-Options
builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection(GitHubOptions.GitHubSettings));

// 2. רישום השירות במערכת (Dependency Injection)
// זה אומר למערכת: בכל פעם שמישהו מבקש IGitHubService, תן לו את GitHubService
builder.Services.AddScoped<IGitHubService, GitHubService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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

app.UseAuthorization();

app.MapControllers();

app.Run();
