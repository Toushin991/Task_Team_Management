using DAL.Domain;
using DAL.UnitOfWork;

namespace BLL.Services
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(User user);
    }
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            // Start transaction (optional, if you need atomic ops)
            await _unitOfWork.BeginTransaction();
            try
            {
                // Add user to repository
                await _unitOfWork.UserRepository.Add(user);

                // Save changes
                await _unitOfWork.CompleteAsync();

                // Commit transaction
                await _unitOfWork.CommitTransaction();

                return user;
            }
            catch
            {
                // Rollback in case of error
                await _unitOfWork.RollbackTransaction();
                throw;
            }
        }
    }
}
