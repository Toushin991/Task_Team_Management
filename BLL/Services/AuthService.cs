using DAL.Domain;
using DAL.UnitOfWork;
using BLL.Security;

namespace BLL.Services
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(string userName, string email, string password, string? role = null);
        Task<User?> ValidateUserAsync(string userName, string password);
    }
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;

        public AuthService(IUnitOfWork uow) => _uow = uow;

        public async Task<User> RegisterAsync(string userName, string email, string password, string? role = null)
        {
            // check duplicate
            var exists = await _uow.UserRepository.FindFirstOrDefault(u => u.FullName == userName);
            if (exists != null) throw new InvalidOperationException("Username already exists.");

            PasswordHasher.CreateHash(password, out var hash, out var salt);

            var user = new User
            {
                FullName = userName,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = role ?? "User"
            };

            await _uow.UserRepository.Add(user);
            await _uow.CompleteAsync();
            return user;
        }

        public async Task<User?> ValidateUserAsync(string userName, string password)
        {
            var user = await _uow.UserRepository.FindFirstOrDefault(u => u.FullName == userName);
            if (user == null) return null;

            return PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt) ? user : null;
        }
    }
}
