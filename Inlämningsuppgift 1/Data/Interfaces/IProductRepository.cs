using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Requests;

namespace Inlämningsuppgift_1.Data.Interfaces
{
    public interface IProductRepository
    {
        bool IncreaseStock(int id, int quantityChange);
        Product Create(string name, decimal price, int stock);
        List<Product> GetAll();
        Product? GetById(int id);
        List<Product> Search(string? query);
        bool UpdateProduct(DecreaseProductRequest p);
    }
}