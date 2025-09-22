using BussinessLayer.Contracts;
using DataAccessLayer.Models;
using DataAccessLayer.Contracts;
using Shared.Enums;

namespace BussinessLayer.Services
{
    public partial class UserService : IUserServices
    {
        private readonly IUserRepo _userRepo;
        private readonly JWTService _jwtService;
        public UserService(IUserRepo userRepo, JWTService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }
        public Task RegisterUserAsync(string username, string password)
        {
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 18);

            var user = new User
            {
                Username = username,
                Password = hashedPassword
            };

            if (user.Username.ToLower() == "superadmin")
            {
                user.Role = UserRole.Admin;
                user.ApprovalStatusForAdmin = Status.Approved;
                user.ApprovalStatusForUser = Status.Approved;
                user.WriteAccess = WriteAccess.ReadWrite;
            }
            return _userRepo.AddUserAsync(user);
        }

        public async Task<string> LoginUserAsync(string username, string password)
        {
            var user = await _userRepo.GetUserByUserNameAsync(username);
            var isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
            if (user == null || !isPasswordValid)
            {
                throw new UnauthorizedAccessException("Invalid username or password");
            }
            var token = _jwtService.GenerateToken(user.Id, username, user.Role);
            return token;

        }


        public async Task<UserRole> GetUserRoleAsync(int id)
        {
            var user = await _userRepo.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            return user.Role;
        }

        public async Task<IEnumerable<QAThread>> GetUserQuestionsAsync(int userId)
        {
            var questions = await _userRepo.GetUserQuestionsAsync(userId);
            return questions;
        }
        public async Task<IEnumerable<QAThread>> GetUserAnswersAsync(int userId)
        {
            var answers = await _userRepo.GetUserAnswersAsync(userId);
            return answers;
        }

        public async Task<IEnumerable<User>> GetPendingApprovalsForUserAccess()
        {
            var Users = await _userRepo.GetPendingApprovalsForUserAccess();
            return Users;
        }

        public async Task<IEnumerable<User>> GetPendingApprovalsForAdminAccess()
        {
            var Users = await _userRepo.GetPendingApprovalsForAdminAccess();
            return Users;
        }

        public async Task ApplyForPostAccessAsync(int userId)
        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (user.Role != UserRole.User)
            {
                throw new InvalidOperationException("Only users can apply for post access");
            }

            user.WriteAccess = WriteAccess.Requested;
            await _userRepo.UpdateUserAsync(user);
        }

        public async Task UpdateUserPostAccessAsync(int userId, int adminId, bool isApproved)
        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            var admin = await _userRepo.GetUserByIdAsync(adminId);

            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (admin == null || admin.Role != UserRole.Admin)
            {
                Console.WriteLine($"Only admins can approve post access. Admin Role: {admin.Role}, User Role: {UserRole.Admin}");
                throw new UnauthorizedAccessException("Only admins can approve post access");
            }
            if (!isApproved)
            {
                user.WriteAccess = WriteAccess.Rejected;
                
            }
            else
            {
                user.WriteAccess = WriteAccess.ReadWrite;
            }
            await _userRepo.UpdateUserAsync(user);
        }

        public async Task<IEnumerable<User>> GetPendingApprovalsForPostAccess()
        {
            var users = await _userRepo.GetPendingApprovalsForPostAccess();
            return users;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllUsersAsync();
            return users;
        }

        public async Task UpdateUserApprovalAsync(int userId, int adminId, bool isApproved)

        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            var admin = await _userRepo.GetUserByIdAsync(adminId);

            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (admin == null || admin.Role != UserRole.Admin)
            {
                Console.WriteLine($"Only admins can approve users. Admin Role: {admin.Role}, User Role: {UserRole.Admin}");
                throw new UnauthorizedAccessException("Only admins can approve users");
            }
            if (!isApproved)
            {
                user.ApprovalStatusForUser = Status.Rejected;
                user.WriteAccess = WriteAccess.Rejected;
                user.ApprovalStatusForAdmin = Status.Rejected;
            }
            else
            {
                user.ApprovalStatusForUser = Status.Approved;
                user.Role = UserRole.User;
            }
            await _userRepo.UpdateUserAsync(user);
        }

        public async Task ApplyForAdminAsync(int adminId)
        {
            var admin = await _userRepo.GetUserByIdAsync(adminId);
            // Console.WriteLine(admin.Role);
            if (admin == null)
            {
                throw new KeyNotFoundException("Admin not found");
            }

            if (admin.Role != UserRole.User)
            {
                throw new InvalidOperationException("Only users can apply for admin role");
            }

            admin.ApprovalStatusForAdmin = Status.Pending;
            await _userRepo.UpdateUserAsync(admin);
        }

        public async Task UpdateAdminApprovalAsync(int RequestedadminId, int ApproverAdminId, bool isApproved)
        {
            var admin = await _userRepo.GetUserByIdAsync(RequestedadminId);
            var superAdmin = await _userRepo.GetUserByIdAsync(ApproverAdminId);

            // Console.WriteLine(admin.Role + " " + superAdmin.Role);

            if (admin == null)
            {
                Console.WriteLine("Admin not found");
                throw new KeyNotFoundException("Admin not found");
            }

            if (superAdmin == null || superAdmin.Role != UserRole.Admin)
            {
                Console.WriteLine("Only admins can approve admins");
                throw new UnauthorizedAccessException("Only admins can approve admins");

            }
            if (!isApproved)
            {
                admin.ApprovalStatusForAdmin = Status.Rejected;
                admin.Role = UserRole.User;

            }
            else
            {
                admin.ApprovalStatusForAdmin = Status.Approved;
                admin.Role = UserRole.Admin;
            }
            await _userRepo.UpdateUserAsync(admin);
        }
        
        public async Task DeleteUserAsync(int userId, int adminId)
        {
            var user = await _userRepo.GetUserByIdAsync(userId);
            var admin = await _userRepo.GetUserByIdAsync(adminId);

            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (admin == null || admin.Role != UserRole.Admin)
            {
                Console.WriteLine($"Only admins can delete users. Admin Role: {admin.Role}, User Role: {UserRole.Admin}");
                throw new UnauthorizedAccessException("Only admins can delete users");
            }
            
            await _userRepo.DeleteUserAsync(userId);
        }
    }
    
    public partial class UserService
    {
        public Task<User> GetUserByIdAsync(int id)
        {
            return _userRepo.GetUserByIdAsync(id);
        }
    }
}