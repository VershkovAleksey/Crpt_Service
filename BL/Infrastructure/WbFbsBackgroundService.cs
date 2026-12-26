using Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BL.Infrastructure;

public class WbFbsBackgroundService(ILogger<WbFbsBackgroundService> logger, IServiceScopeFactory scopeFactory)
    : BackgroundService
{
    private readonly ILogger<WbFbsBackgroundService>
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();

                var wbService = scope.ServiceProvider
                    .GetRequiredService<IWbService>();

                await wbService.FillCreatedSupplies();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            finally
            {
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}