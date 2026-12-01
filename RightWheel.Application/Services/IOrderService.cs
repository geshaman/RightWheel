namespace RightWheel.Application.Services
{
    public interface IOrderService
    {
        //Task<int> CreateOrderAsync();

        Task CancelOrderAsync(long id, CancellationToken ct);

        Task<int> CancelExpiredOrdersAsync(CancellationToken ct);
    }
}
