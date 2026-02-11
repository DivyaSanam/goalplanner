using GoalPlannerApi.Endpoints;
using GoalPlannerApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IGoalService, GoalService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Goal Planner API", Version = "v1" });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Goal Planner API v1"));
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.MapGoalEndpoints();

app.Run();
