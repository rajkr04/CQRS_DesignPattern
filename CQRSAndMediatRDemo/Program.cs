using CQRSAndMediatRDemo.Data;
using System.Reflection;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using CQRSAndMediatRDemo.Handlers;
using System.Reflection.Metadata;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(GetStudentListHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(GetStudentByIdHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(CreateStudentHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(DeleteStudentHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(UpdateStudentHandler).Assembly);
});
builder.Services.AddDbContext<DbContextClass>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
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
