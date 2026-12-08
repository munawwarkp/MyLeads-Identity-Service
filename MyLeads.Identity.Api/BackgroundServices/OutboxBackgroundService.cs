using MyLeads.Identity.Application.Features.Outbox.Commands;

namespace MyLeads.Identity.Api.BackgroundServices
{
    public class OutboxBackgroundService(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<OutboxBackgroundService> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = serviceScopeFactory.CreateScope();

                    var processor = scope.ServiceProvider
                        .GetRequiredService<ProcessOutboxMessages>();

                    await processor.ExecuteAsync(stoppingToken);

                }
                catch (OperationCanceledException)
                when(stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch(Exception ex)
                {
                    logger.LogError(
                    ex,
                    "Error occurred while processing Outbox messages.");
                }

                await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken);
            }
        }
    }
}
