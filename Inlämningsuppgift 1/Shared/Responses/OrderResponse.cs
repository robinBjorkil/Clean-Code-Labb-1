namespace Inlämningsuppgift_1.Shared.Responses
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }
        public List<OrderItemResponse> Items { get; set; }
    }
}
