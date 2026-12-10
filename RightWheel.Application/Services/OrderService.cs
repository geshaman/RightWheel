using RightWheel.Application.Repositories;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Services
{
    public class OrderService : IOrderService
    {
        private static readonly Status[] CancellableStatuses = { Status.Pending, Status.Confirmed };

        private readonly IOrderRepository _orders;

        public OrderService(IOrderRepository orders) => _orders = orders;

        public async Task CancelOrderAsync(long id, CancellationToken ct = default)
        {
            var ok = await _orders.TryCancelAsync(id, CancellableStatuses, ct);
            if (!ok) throw new KeyNotFoundException(); // TODO: класс кастомных исключенй
        }

        public async Task<int> CancelExpiredOrdersAsync(CancellationToken ct)
        {
            var ids = await _orders.GetExpiredOrderIdsAsync(DateTime.UtcNow, CancellableStatuses, ct);

            var cancelled = 0;
            
            foreach(var id in ids)
            {
                try
                {
                    if (await _orders.TryCancelAsync(id, CancellableStatuses, ct)) cancelled++;
                }
                catch (Exception ex)
                {
                    // TODO: logger
                }
            }
            return cancelled;
        }

    }
}
