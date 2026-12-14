using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderSearchResponseDto>> SearchOrdersAsync(OrderSearchRequestDto request);
    }
}
