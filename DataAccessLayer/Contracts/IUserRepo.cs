using System.Reflection.Metadata;
using DataAccessLayer.Models;
namespace DataAccessLayer.Contracts
{
    public interface IUserRepo
    {
        Task<User> GetUserByIdAsync(int id);

        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<User> GetUserByUserNameAsync(string username);
        Task AddUserAsync(User user);

        Task UpdateUserAsync(User user);

        Task<IEnumerable<QAThread>> GetUserQuestionsAsync(int userId);

        Task<IEnumerable<QAThread>> GetUserAnswersAsync(int userId);

        Task<IEnumerable<User>> GetPendingApprovalsForUserAccess();

        Task<IEnumerable<User>> GetPendingApprovalsForAdminAccess();

        Task<IEnumerable<User>> GetPendingApprovalsForPostAccess();

        Task DeleteUserAsync(int userId);
    }
}