using Microsoft.EntityFrameworkCore;
using VLottery.Api.Data;
using VLottery.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:5173")
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                      });
});

builder.Services.AddControllers();
builder.Services.AddSignalR();

// Add DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LotteryDbContext>(options =>
    options.UseSqlite(connectionString));


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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

// This middleware is kept to allow easy development with `pnpm run dev`
// For production, when serving files from the same origin, it's not strictly needed.
app.UseCors(MyAllowSpecificOrigins);

// Serve the Vue app static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.MapHub<LotteryHub>("/lotteryHub");

// Fallback to the Vue app for any request that doesn't match API or static files
app.MapFallbackToFile("index.html");

app.Run();
