using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(WideWorldContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Order>> SearchOrdersAsync(OrderSearchRequestDto request)
        {
            //throw new NotImplementedException();
            try
            {
                var query = _context.Orders
                    .AsNoTracking()
                    .Include(o => o.OrderLines)
                    .AsQueryable();

                if (request.OrderId.HasValue)
                {
                    query = query.Where(o => o.OrderId == request.OrderId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.PurchaseOrderNumber))
                {
                    var po = request.PurchaseOrderNumber.Trim();
                    query = query.Where(o =>
                        o.CustomerPurchaseOrderNumber != null &&
                        o.CustomerPurchaseOrderNumber.Contains(po));
                }

                if (request.StartDate.HasValue)
                {
                    var startDate = DateOnly.FromDateTime(request.StartDate.Value);
                    query = query.Where(o => o.OrderDate >= startDate);
                }

                if (request.EndDate.HasValue)
                {
                    var endDate = DateOnly.FromDateTime(request.EndDate.Value);
                    query = query.Where(o => o.OrderDate <= endDate);
                }

                return await query
                    .OrderByDescending(o => o.OrderDate)
                    .ThenByDescending(o => o.OrderId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching Sales.Orders.");
                throw;
            }
        }
    }
}
