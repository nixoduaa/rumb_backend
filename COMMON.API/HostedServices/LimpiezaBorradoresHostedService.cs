using Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Service.Contracts;
using Shared.Transversal;

namespace COMMON.API.HostedServices
{
    /// <summary>
    /// Elimina los borradores vencidos al iniciar la API y luego de forma periódica.
    /// Si una corrida falla, registra el error y la API sigue funcionando.
    /// </summary>
    internal sealed class LimpiezaBorradoresHostedService(
        IServiceScopeFactory scopeFactory,
        ILoggerManager logger,
        IConfiguration configuration) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // No retrasa el arranque de la API mientras Oracle responde.
            await Task.Yield();
            await LimpiarAsync();

            using var temporizador = new PeriodicTimer(TimeSpan.FromMinutes(LeerMinutos()));
            try
            {
                while (await temporizador.WaitForNextTickAsync(stoppingToken))
                    await LimpiarAsync();
            }
            catch (OperationCanceledException)
            {
                // La API se está deteniendo.
            }
        }

        private async Task LimpiarAsync()
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var servicio = scope.ServiceProvider.GetRequiredService<IServiceMujeresBuscadorasManager>();
                var eliminados = await servicio.BorradorService.EliminarVencidosAsync();
                if (eliminados > 0)
                    logger.LogInfo($"Limpieza de borradores: se eliminaron {eliminados} borradores vencidos.");
            }
            catch (Exception ex)
            {
                logger.LogError($"Error en la limpieza de borradores vencidos: {ex.Message}", ex);
            }
        }

        private int LeerMinutos()
        {
            var valores = new ParametrosBorradores();
            return int.TryParse(configuration[$"{ParametrosBorradores.Seccion}:{nameof(ParametrosBorradores.MinutosLimpieza)}"], out var minutos) && minutos > 0
                ? minutos
                : valores.MinutosLimpieza;
        }
    }
}
