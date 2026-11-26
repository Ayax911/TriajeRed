// C4 nivel 3: Worker de atención y reintentos | Restricción: R4
namespace TriajeRed.Worker;

public class DesencoladorService : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.CompletedTask;
}
