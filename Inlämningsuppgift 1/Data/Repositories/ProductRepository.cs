using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Requests;

namespace Inlämningsuppgift_1.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private List<Product> _products = new List<Product>();

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> Search(string? query)
        {
            if (string.IsNullOrWhiteSpace(query)) return _products.ToList();
            var q = query!.ToLowerInvariant();

            return _products.Where(p => p.Name.ToLowerInvariant().Contains(q) || p.Price.ToString().Contains(q)).ToList();
        }

        public Product Create(string name, decimal price, int stock)
        {
            var newId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
            var p = new Product { Id = newId, Name = name, Price = price, Stock = stock };
            _products.Add(p);
            return p;
        }

        public bool IncreaseStock(int id, int quantityChange)
        {
            var product = GetById(id);
            if (product == null) return false;
            product.Stock += quantityChange;
            return true;
        }

        public bool UpdateProduct(DecreaseProductRequest productRequest)
        {
            Product product = new Product()
            {
                Name = productRequest.Name,
                Price = productRequest.Price,
                Stock = productRequest.Stock,
                Id = 0
            };
            
            var existing = GetById(productRequest.Id);
            if (existing == null) return false;
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Stock = product.Stock;

            return true;
        }
    }
}
