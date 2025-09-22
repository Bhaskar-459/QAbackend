using DataAccessLayer.Contracts;
using DataAccessLayer.Models;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public class UserRepo : IUserRepo
{
    private readonly QADbContext _context;

    public UserRepo(QADbContext context)
    {
        _context = context;
    }

    public async Task<User> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task AddUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User> GetUserByUserNameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync<User>(u => u.Username == username);
    }

    public async Task<IEnumerable<QAThread>> GetUserQuestionsAsync(int userId)
    {
        return await _context.QAThreads
            .Include(t => t.AskedBy)
            .Include(t => t.Answers)
            .ThenInclude(a => a.AnsweredBy)
            .Where(t => t.AskedById == userId)

            .ToListAsync();
    }

    public async Task<IEnumerable<QAThread>> GetUserAnswersAsync(int userId)
    {
        return await _context.Answers
            .Where(a => a.AnsweredById == userId)
            .Select(a => a.Thread)
            .Distinct()
            .Include(t => t.Answers)
            .ThenInclude(a => a.AnsweredBy)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetPendingApprovalsForUserAccess()
    {
        return await _context.Users
        .Where(t => t.ApprovalStatusForUser == Status.Pending)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetPendingApprovalsForPostAccess()
    {
        return await _context.Users
        .Where(t => t.WriteAccess == WriteAccess.Requested)
        .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetPendingApprovalsForAdminAccess()
    {
        return await _context.Users
        .Where(t => t.ApprovalStatusForAdmin == Status.Pending)
        .ToListAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    
    public async Task DeleteUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            // Remove related questions and answers -- make null the foreign key for answers
            var userQuestions = _context.QAThreads.Where(q => q.AskedById == userId);
            var userAnswers = _context.Answers.Where(a => a.AnsweredById == userId);
            _context.Answers.Where(a => a.AnsweredById == userId).ToList().ForEach(a => a.AnsweredById = null);
            _context.QAThreads.Where(q => q.AskedById == userId).ToList().ForEach(q => q.AskedById = null);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
} 