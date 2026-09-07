using MediatR;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Application.Interfaces;
using Infrastructure.Repositories;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Application.UseCases.Reservations.Commands;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontEnd", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)//Permite cualquier origen(desarrollo)
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});
//registrar el db context y la cadena de conexion en json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMediatR(typeof(Application.Result).Assembly);
//registrar el mediatr para que pueda ser inyectado en los controladores

//registrar todos los repositorios y servicios en el contenedor de inyeccion de dependencias
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<ISeatRepository, SeatRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<ISectorRepository, SectorRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

//Registrar los servicios de la capa de aplicacion, auditlog y user no tienen servicios, ya que no tienen logica de negocio, solo son repositorios
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ISeatService, SeatService>();
builder.Services.AddScoped<ISectorService, SectorService>();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("PermitirFrontEnd");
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
