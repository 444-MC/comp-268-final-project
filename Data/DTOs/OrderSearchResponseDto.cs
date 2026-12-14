namespace WWI.WebAPI.Data.DTOs
{
    public class OrderSearchResponseDto
    {
        public int OrderId { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly? EstimatedDeliveryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
