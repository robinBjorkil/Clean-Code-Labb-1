using Inlämningsuppgift_1.Data.Models;

namespace Inlämningsuppgift_1.Data.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(int id);
        User? GetUserByToken(string token);
        string? Login(string username, string password);
        bool Register(string username, string password, string email);
    }
}