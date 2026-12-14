using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private IOrderService _orderService;
        private ILogger<OrdersController> _logger;

        public OrdersController(IOrderService service, ILogger<OrdersController> logger)
        {
            _orderService = service;
            _logger = logger;
        }

        // GET: api/orders/search?orderId=1&purchaseOrderNumber=10392&startDate=2013-01-01&endDate=2013-12-31
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<OrderSearchResponseDto>>> SearchOrders([FromQuery] OrderSearchRequestDto request)
        {
            if (request.OrderId.HasValue && request.OrderId.Value <= 0)
            {
                return BadRequest("OrderId must be greater than 0.");
            }

            if (request.StartDate.HasValue && request.EndDate.HasValue && request.StartDate.Value.Date > request.EndDate.Value.Date)
            {
                return BadRequest("StartDate cannot be later than EndDate.");
            }

            try
            {
                var results = await _orderService.SearchOrdersAsync(request);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling GET api/orders/search.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching orders.");
            }
        }
    }
}
