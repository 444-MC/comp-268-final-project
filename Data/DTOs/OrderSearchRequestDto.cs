namespace WWI.WebAPI.Data.DTOs
{
    public class OrderSearchRequestDto
    {
        public int? OrderId { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
