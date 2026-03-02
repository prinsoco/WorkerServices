using ApiWorkerService.Services;

namespace ApiWorkerService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ApiClientService _apiService;

    public Worker(ILogger<Worker> logger, ApiClientService apiService)
    {
        _logger = logger;
        _apiService = apiService;
    }

    /*protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Servicio iniciado");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Ejecutando tarea: {time}", DateTimeOffset.Now);

            var result = await _apiService.PostDataAsync();

            if (!string.IsNullOrEmpty(result))
            {
                _logger.LogInformation("Respuesta recibida: {data}", result);
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }

        _logger.LogInformation("Servicio detenido");
    }*/

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Servicio iniciado");

        var paramTiempo = _apiService.DataParametro().GetAwaiter().GetResult();

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;

            int hora = 0;
            int minuto = 0;

            string[] paramT = null;
            if(paramTiempo != null && !string.IsNullOrEmpty(paramTiempo?.Valor))
            {
                paramT = paramTiempo?.Valor.Split(":");
            }

            // Hora programada (02:00 AM)
            var scheduledTime = new DateTime(
                now.Year,
                now.Month,
                now.Day,
                paramT == null ? 23 : int.Parse(paramT[0]+""), paramT == null ? 30 : int.Parse(paramT[1]+""), 0);

            // Si ya pasó la hora de hoy, programar para mañana
            if (now > scheduledTime)
            {
                scheduledTime = scheduledTime.AddDays(1);
            }

            var delay = scheduledTime - now;

            _logger.LogInformation("Próxima ejecución: {scheduledTime}", scheduledTime);

            await Task.Delay(delay, stoppingToken);

            try
            {
                _logger.LogInformation("Ejecutando tarea: {time}", DateTimeOffset.Now);

                var result = await _apiService.PostDataAsync();

                if (!string.IsNullOrEmpty(result))
                {
                    _logger.LogInformation("Respuesta recibida: {data}", result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ejecutando tarea programada");
            }
        }

        _logger.LogInformation("Servicio detenido");
    }
}
