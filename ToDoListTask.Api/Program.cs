using Microsoft.EntityFrameworkCore;
using ToDoListTask.Api.Infrastracture.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TaskConnection")));

var app = builder.Build();

app.MapControllers();

app.Run();