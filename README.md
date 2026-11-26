```text
TriajeRed/
├── src/
│   ├── TriajeRed.Dominio/            # no referencia a nadie ni a EF Core / ASP.NET
│   │   ├── Triaje/                   # Triaje, RespuestaTriaje, ClasificadorClinico
│   │   ├── Cuestionario/             # MotorCuestionario, RamaClinica, ReglaRama (ADR-3, R5)
│   │   └── Hospitales/               # Hospital, OcupacionHospital, AsignadorHospital
│   ├── TriajeRed.Aplicacion/         # casos de uso y puertos; solo referencia a Dominio
│   │   ├── CasosDeUso/
│   │   │   ├── RecibirLoteRespuestas.cs       # recibe los lotes de la app (R2)
│   │   │   ├── ClasificarYAsignar.cs
│   │   │   ├── ConsultarOcupacion.cs
│   │   │   ├── RegistrarSolicitudHospital.cs  # encola y responde sin bloquear (R3)
│   │   │   └── EnviarTriajeAHospital.cs       # lo ejecuta el worker (R4)
│   │   ├── Puertos/                  # IRepositorioTriajes, IRepositorioReglas,
│   │   │                             # IRepositorioOcupacion, IColaSolicitudesHospital,
│   │   │                             # IConsultaOcupacionHospitales, INotificadorHospital
│   │   └── PoliticaReintento.cs
│   ├── TriajeRed.Infraestructura/    # adaptadores de salida (implementan los puertos)
│   │   ├── Persistencia/             # DbContext EF Core, migraciones, repositorios
│   │   ├── Cola/                     # cola sobre tabla de SQL Server
│   │   └── RedHospitalaria/          # HttpClient hacia los 6 hospitales
│   ├── TriajeRed.Api/                # proceso 1: adaptadores de entrada
│   │   ├── Controladores/            # Triajes, Ocupacion, ConsultaHospitalaria
│   │   └── Program.cs
│   └── TriajeRed.Worker/             # proceso 2 (R4)
│       ├── DesencoladorService.cs
│       └── Program.cs
└── tests/
    ├── TriajeRed.Arquitectura.Tests/ # NetArchTest: reglas de dependencias
    └── TriajeRed.Dominio.Tests/      # reglas clínicas por rama
```

# TriajeRed: correspondencia entre el C4 nivel 3 y la estructura de carpetas

| Componente del C4 | Carpeta |
|---|---|
| Controlador REST de triajes y lotes, Controlador de ocupación, Controlador de consulta hospitalaria | `Api/Controladores/` |
| Motor de cuestionario adaptativo | `Dominio/Cuestionario/` |
| Clasificador clínico y asignador | Reglas en `Dominio/Triaje/` y `Dominio/Hospitales/`; orquestación en `Aplicacion/CasosDeUso/ClasificarYAsignar.cs` |
| Gestor de solicitud de triaje | `Aplicacion/CasosDeUso/RegistrarSolicitudHospital.cs` |
| Repositorio de triaje, reglas y cola | `Infraestructura/Persistencia/` y `Infraestructura/Cola/` |
| Cliente HTTP red hospitalaria | `Infraestructura/RedHospitalaria/` |
| Worker de atención y reintentos | `TriajeRed.Worker/` |
