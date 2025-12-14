using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Interfaces
{
    public interface IUserService
    {
        bool Register(string username, string password, string email);
        string? Login(string username, string password);
        UserResponse? GetById(int id);
        UserResponse? GetUserByToken(string token);  
    }
}
