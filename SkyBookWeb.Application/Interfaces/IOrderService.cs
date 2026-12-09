using SkyBookWeb.Core.Entities;
using SkyBookWeb.Core.Specifications;

namespace SkyBookWeb.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderHeader> CreateOrderAsync(OrderHeader orderHeader);
        Task<OrderHeader> GetOrdersByIdAsync(OrderSpecParams specParams);
        Task UpdateAsync(OrderHeader order);
        Task UpdateStatus(int id, string status, string? carrier = null, string? trackingNumner = null);
        Task<IEnumerable<OrderHeader>> GetAllOrderAsync(OrderSpecParams specParams);
    }
}
