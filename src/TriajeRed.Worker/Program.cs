// Raíz de composición del worker (R4): mismo código de Aplicación e Infraestructura, otro proceso. Excluido de las reglas.
using TriajeRed.Worker;
using Microsoft.EntityFrameworkCore;
using TriajeRed.Aplicacion.CasosDeUso;
using TriajeRed.Aplicacion.Puertos;
using TriajeRed.Infraestructura.Cola;
using TriajeRed.Infraestructura.Persistencia;
using TriajeRed.Infraestructura.RedHospitalaria;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<TriajeRedDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("TriajeRed")));
builder.Services.AddScoped<IRepositorioTriajes, RepositorioTriajes>();
builder.Services.AddScoped<IRepositorioReglas, RepositorioReglas>();
builder.Services.AddScoped<IRepositorioOcupacion, RepositorioOcupacion>();
builder.Services.AddScoped<IColaSolicitudesHospital, ColaSolicitudesSqlServer>();
builder.Services.AddHttpClient<ClienteHospitalesHttp>();
builder.Services.AddTransient<IConsultaOcupacionHospitales>(sp => sp.GetRequiredService<ClienteHospitalesHttp>());
builder.Services.AddTransient<INotificadorHospital>(sp => sp.GetRequiredService<ClienteHospitalesHttp>());
builder.Services.AddScoped<EnviarTriajeAHospital>();
builder.Services.AddHostedService<DesencoladorService>();

var host = builder.Build();
host.Run();
