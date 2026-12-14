using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> SearchOrdersAsync(OrderSearchRequestDto request);
    }
}
