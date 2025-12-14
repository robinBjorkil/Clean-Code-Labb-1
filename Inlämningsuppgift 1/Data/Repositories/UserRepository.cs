using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;

namespace Inlämningsuppgift_1.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private Dictionary<string, int> _tokens = new Dictionary<string, int>();

        private List<User> _users = new List<User>();

        public bool Register(string username, string password, string email)
        {
            if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))) return false;
            var id = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
            _users.Add(new User { Id = id, Username = username, Password = password, Email = email });
            return true;
        }

        public string? Login(string username, string password)
        {
            var u = _users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && x.Password == password);
            if (u == null) return null;
            var token = "token-" + Guid.NewGuid().ToString();
            _tokens[token] = u.Id;
            return token;
        }

        public User? GetUserByToken(string token)
        {
            if (_tokens.TryGetValue(token, out var userId))
            {
                return _users.FirstOrDefault(u => u.Id == userId);
            }
            return null;
        }

        public User? GetById(int id)
        {
             
            var user = _users.FirstOrDefault(u => u.Id == id);
            if(user == null) return null;
            return user;
        }
    }
}
