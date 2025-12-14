using Inlämningsuppgift_1.Core.Interfaces;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool Register(string username, string password, string email)
        {
           return _userRepository.Register(username, password, email);
        }

        public string? Login(string username, string password)
        {
            return _userRepository.Login(username, password);
        }

        public UserResponse? GetUserByToken(string token)
        {
            var user = _userRepository.GetUserByToken(token);
            if (user is null) return null;

            var response = new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            };
            return response;
        }

        public UserResponse? GetById(int id)
        {
            var user = _userRepository.GetById(id);
            if (user is null) return null;

            var response = new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            };
            return response;
        }
    }
}
