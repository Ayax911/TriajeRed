// C4 nivel 3: Repositorio de triaje, reglas y cola | Restricción: —
using Microsoft.EntityFrameworkCore;
namespace TriajeRed.Infraestructura.Persistencia;

public class TriajeRedDbContext : DbContext
{
    public TriajeRedDbContext(DbContextOptions<TriajeRedDbContext> opciones) : base(opciones)
    {
    }
}
