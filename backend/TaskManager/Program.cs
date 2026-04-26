using Microsoft.EntityFrameworkCore;
using TaskManager.Database;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<TaskManagerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            // In development allow any origin to simplify local testing (adjust for production)
            if (builder.Environment.IsDevelopment())
            {
                policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
            }
            else
            {
                policy
                    .WithOrigins("http://localhost:3000", "https://localhost:3000", "http://localhost:3005", "https://localhost:3005")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            }
        });
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
