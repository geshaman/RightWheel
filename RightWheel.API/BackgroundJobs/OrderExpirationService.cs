using RightWheel.Application.Services;

namespace RightWheel.API.BackgroundJobs
{
    public class OrderExpirationService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OrderExpirationService> _logger;

        public OrderExpirationService(IServiceScopeFactory scopeFactory, ILogger<OrderExpirationService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IOrderService>();
                    int cancelled = await service.CancelExpiredOrdersAsync(stoppingToken);
                    _logger.LogInformation("Отменено просроченных заявок: {Count}", cancelled);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
                catch (Exception ex) 
                {
                    _logger.LogError(ex, "Ошибка при отмене просроченных заявок");
                }
            }
        }
    }
}
