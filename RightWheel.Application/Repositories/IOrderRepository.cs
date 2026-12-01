using RightWheel.Domain.Models;

namespace RightWheel.Application.Repositories
{
    public interface IOrderRepository
    {
        Task<List<long>> GetExpiredOrderIdsAsync(DateTime now, IReadOnlyCollection<Status> statuses, CancellationToken ct);

        Task<bool> TryCancelAsync(long id, IReadOnlyCollection<Status> cancellableStatuses, CancellationToken ct);
    }
}
