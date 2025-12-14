using Inlämningsuppgift_1.Shared.Requests;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Interfaces
{
    public interface IProductService
    {
        IEnumerable<ProductResponse> GetAll();
        ProductResponse? GetById(int id);
        IEnumerable<ProductResponse> Search(string? query);
        ProductResponse Create(string name, decimal price, int stock);
        bool IncreaseStock(int id, int amount);
        bool UpdateProduct(DecreaseProductRequest p);
    }
}
