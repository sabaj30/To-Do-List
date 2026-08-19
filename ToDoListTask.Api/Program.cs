using Microsoft.EntityFrameworkCore;
using ToDoListTask.Api.ExceptionHandling;
using ToDoListTask.Api.Infrastracture.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();

builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TaskConnection")));

var app = builder.Build();
app.UseExceptionHandler();
app.MapControllers();

app.Run();