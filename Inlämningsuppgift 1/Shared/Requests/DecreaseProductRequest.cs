namespace Inlämningsuppgift_1.Shared.Requests
{
    public class DecreaseProductRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
