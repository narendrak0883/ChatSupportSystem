using ChatSupport.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ChatSupport.Infrastructure.BackgroundServices
{
    public class SessionMonitorBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SessionMonitorBackgroundService> _logger;
        private readonly TimeSpan _monitorInterval = TimeSpan.FromSeconds(1);

        public SessionMonitorBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<SessionMonitorBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Session Monitor Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var sessionMonitor = scope.ServiceProvider.GetRequiredService<ISessionMonitorService>();
                    var agentCoordinator = scope.ServiceProvider.GetRequiredService<IAgentCoordinatorService>();

                    await sessionMonitor.MonitorSessionsAsync();
                    await agentCoordinator.AssignPendingSessionsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in session monitoring cycle.");
                }

                await Task.Delay(_monitorInterval, stoppingToken);
            }

            _logger.LogInformation("Session Monitor Background Service stopped.");
        }
    }
}
