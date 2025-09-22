using Shared.Enums;
using DataAccessLayer.Models;

namespace BussinessLayer.Contracts
{
    public interface IUserServices
    {
        Task RegisterUserAsync(string username, string password);
        Task<User> GetUserByIdAsync(int id);

        Task<UserRole> GetUserRoleAsync(int id);

        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<string> LoginUserAsync(string username, string password);

        Task<IEnumerable<QAThread>> GetUserQuestionsAsync(int userId);

        Task<IEnumerable<QAThread>> GetUserAnswersAsync(int userId);

        Task<IEnumerable<User>> GetPendingApprovalsForUserAccess();

        Task<IEnumerable<User>> GetPendingApprovalsForAdminAccess();

        Task ApplyForAdminAsync(int adminId);

        Task ApplyForPostAccessAsync(int userId);

        Task<IEnumerable<User>> GetPendingApprovalsForPostAccess();

        Task UpdateUserPostAccessAsync(int userId, int adminId, bool isApproved);

        Task UpdateUserApprovalAsync(int userId, int adminId, bool isApproved);

        Task UpdateAdminApprovalAsync(int adminId, int superAdminId, bool isApproved);
        
        Task DeleteUserAsync(int userId, int adminId);

    }
}