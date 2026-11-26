// Raíz de composición: cada puerto con su adaptador. Excluido de las reglas de arquitectura.
using Microsoft.EntityFrameworkCore;
using TriajeRed.Aplicacion.CasosDeUso;
using TriajeRed.Aplicacion.Puertos;
using TriajeRed.Infraestructura.Cola;
using TriajeRed.Infraestructura.Persistencia;
using TriajeRed.Infraestructura.RedHospitalaria;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<TriajeRedDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("TriajeRed")));
builder.Services.AddScoped<IRepositorioTriajes, RepositorioTriajes>();
builder.Services.AddScoped<IRepositorioReglas, RepositorioReglas>();
builder.Services.AddScoped<IRepositorioOcupacion, RepositorioOcupacion>();
builder.Services.AddScoped<IColaSolicitudesHospital, ColaSolicitudesSqlServer>();
builder.Services.AddHttpClient<ClienteHospitalesHttp>();
builder.Services.AddTransient<IConsultaOcupacionHospitales>(sp => sp.GetRequiredService<ClienteHospitalesHttp>());
builder.Services.AddTransient<INotificadorHospital>(sp => sp.GetRequiredService<ClienteHospitalesHttp>());
builder.Services.AddScoped<RecibirLoteRespuestas>();
builder.Services.AddScoped<ClasificarYAsignar>();
builder.Services.AddScoped<ConsultarOcupacion>();
builder.Services.AddScoped<RegistrarSolicitudHospital>();

var app = builder.Build();

app.MapControllers();

app.Run();
