using JobListingsAPI.Data;
using JobListingsAPI.Filters;
using JobListingsAPI.Interfaces;
using JobListingsAPI.Middleware;
using JobListingsAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ===== SERVICES =====

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext Registration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// IJobService → JobService — Scoped لأن الـ DbContext نفسه Scoped
builder.Services.AddScoped<IJobService, JobService>();

// ValidateJobFilter لازم يتسجل عشان نقدر نستخدم ServiceFilter
builder.Services.AddScoped<ValidateJobFilter>();

var app = builder.Build();

// ===== MIDDLEWARE PIPELINE =====

// 1. Swagger — في Development بس
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. UseExceptionHandler — لازم يكون في الأول عشان يـ catch أي error في أي middleware بعده
app.UseExceptionHandler("/error");

// 3. Custom Request Logger — بعد الـ exception handler عشان لو حصل error يتلوج برضو
app.UseMiddleware<RequestLoggerMiddleware>();

// 4. UseHttpsRedirection — بيحول HTTP لـ HTTPS
app.UseHttpsRedirection();

// 5. UseAuthorization — لازم يكون قبل MapControllers
app.UseAuthorization();

app.MapControllers();

app.Run();