using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IStockItemRepository _stockItemRepo;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IOrderRepository repo, ILogger<OrderService> logger)
        {
            _orderRepo = repo;
            _logger = logger;

        }

        public async Task<IEnumerable<OrderSearchResponseDto>> SearchOrdersAsync(OrderSearchRequestDto request)
        {
            //throw new NotImplementedException();
            var orders = await _orderRepo.SearchOrdersAsync(request);

            return orders.Select(order => new OrderSearchResponseDto
            {
                OrderId = order.OrderId,
                PurchaseOrderNumber = order.CustomerPurchaseOrderNumber,
                OrderDate = order.OrderDate,
                EstimatedDeliveryDate = order.ExpectedDeliveryDate,
                Status = MapStatus(order),
                Description = order.OrderLines.FirstOrDefault()?.Description
            });
        }

        private static string MapStatus(Order order)
        {
            if (order.PickingCompletedWhen.HasValue)
            {
                return "Picked / Shipped";
            }

            return "Pending Picking";
        }
    }
}
