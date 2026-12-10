using Microsoft.EntityFrameworkCore;
using RightWheel.Application.Repositories;
using RightWheel.Domain.Models;

namespace RightWheel.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;

        public OrderRepository(AppDbContext db) => _db = db;

        public async Task<List<long>> GetExpiredOrderIdsAsync(DateTime now, IReadOnlyCollection<Status> statuses, CancellationToken ct)
        {
            var ids = await _db.Orders
                .Where(o => statuses.Contains(o.Status) && (o.OrderEndTime < now))
                .Select(o => o.Id)
                .ToListAsync(ct);
            return ids;
        }

        public async Task<bool> TryCancelAsync(long id, IReadOnlyCollection<Status> cancellableStatuses, CancellationToken ct)
        {
            var order = await _db.Orders
                .AsNoTracking()
                .Where(o => o.Id == id)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(ct);
            if (order is null) return false;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            var affected = await _db.Orders
                     .Where(o => o.Id == id && cancellableStatuses.Contains(o.Status))
                     .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, Status.Canceled), ct);
            if (affected == 0)
            {
                await tx.RollbackAsync();
                return false;
            }
            foreach (var item in order.Items)
            {
                await _db.Parts
                    .Where(p => p.Id == item.PartId)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Quantity, p => p.Quantity + item.PartQuantity), ct);
            }
            await tx.CommitAsync(ct);
            return true;
        }
    }
}
