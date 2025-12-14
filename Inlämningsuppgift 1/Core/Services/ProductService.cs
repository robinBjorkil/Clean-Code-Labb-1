using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Shared.Requests;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Services
{
    

    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IEnumerable<ProductResponse> GetAll()
        {
            return _productRepository.GetAll()
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock
                });
        }

        public ProductResponse? GetById(int id)
        {
            var product = _productRepository.GetById(id);
            if(product == null)
            {
                return null;
            }
            var response = new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            };
            return response;
        } 

        public IEnumerable<ProductResponse> Search(string? query)
        {
            return _productRepository.Search(query)
                .Select(p => new ProductResponse
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock
                });
        }

        public ProductResponse Create(string name, decimal price, int stock)
        {
            var product = _productRepository.Create(name, price, stock);
            var response = new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock
            };
            return response;
        }

        public bool IncreaseStock(int id, int quantityChange)
        {
            return _productRepository.IncreaseStock(id, quantityChange);
        }

        public bool UpdateProduct(DecreaseProductRequest p)
        {
            return _productRepository.UpdateProduct(p);
        }
    }
}
