using DataAccessLayer.Contracts;
using DataAccessLayer.Models;
using BussinessLayer.Contracts;
using Shared.Enums;


namespace BussinessLayer.Services;

public class ThreadService : IThreadServices
{
    private readonly IQAThreadRepo _threadRepo;
    private readonly IUserServices _userService;

    public ThreadService(IQAThreadRepo threadRepo, IUserServices userService)
    {
        _threadRepo = threadRepo;
        _userService = userService;
    }

    public async Task<QAThread> CreateThreadAsync(string Question, int AskedById)
    {
        var thread = new QAThread
        {
            Question = Question,
            AskedById = AskedById,
        };
        await _threadRepo.AddThreadAsync(thread);
        
        return thread;
    }
    public Task<IEnumerable<QAThread>> GetAllThreadsAsync()
    {
        return _threadRepo.GetAllThreadsAsync();
    }
    public Task<QAThread> GetThreadByIdAsync(int id)
    {
        return _threadRepo.GetThreadByIdAsync(id);
    }

    public Task AddThreadAsync(QAThread thread)
    {
        return _threadRepo.AddThreadAsync(thread);
    }

    public Task AddAnswerAsync(int threadId, Answer answer, int AnsweredById)
    {
        return _threadRepo.AddAnswerAsync(threadId, answer, AnsweredById);
    }

    public async Task UpdateThreadAsync(int threadId, string Question, int UserId)
    {
        var userRole = await _userService.GetUserRoleAsync(UserId);

        await _threadRepo.UpdateThreadAsync(threadId, Question, UserId, userRole);

        return;
    }

    public async Task UpdateAnswerAsync(int answerId, string Response, int UserId)
    {
        var userRole = await _userService.GetUserRoleAsync(UserId);

        await _threadRepo.UpdateAnswerAsync(answerId, Response, UserId, userRole);

        return;
    }

    public async Task EndThreadAsync(int threadId, int UserId)
    {
        var QAthread = await GetThreadByIdAsync(threadId);
        if (QAthread == null)
        {
            throw new Exception("Thread not found");
        }
        var userRole = await _userService.GetUserRoleAsync(UserId);
        if (QAthread.AskedById != UserId && userRole != UserRole.Admin)
        {
            throw new UnauthorizedAccessException("You are not authorized to end this thread");
        }

        QAthread.IsEnded = true;
        await _threadRepo.EndThreadAsync(QAthread);


        return;
    }

    public async Task DeleteThreadAsync(int threadId, int UserId)
    {
        var QAthread = await GetThreadByIdAsync(threadId);
        if (QAthread == null)
        {
            throw new Exception("Thread not found");
        }
        var userRole = await _userService.GetUserRoleAsync(UserId);
        if (QAthread.AskedById != UserId && userRole != UserRole.Admin)
        {
            throw new UnauthorizedAccessException("You are not authorized to delete this thread");
        }

        await _threadRepo.DeleteThreadAsync(threadId);

        return;
    }

    public async Task DeleteAnswerAsync(int answerId, int UserId)
    {
        var userRole = await _userService.GetUserRoleAsync(UserId);
        var answer = await _threadRepo.GetAnswerByIdAsync(answerId);

        if (answer == null)
        {
            throw new Exception("Answer not found");
        }

        if (answer.AnsweredById != UserId && userRole != UserRole.Admin)
        {
            throw new UnauthorizedAccessException("You are not authorized to delete this answer");
        }

        // Assuming you have a method in your repository to delete an answer
        await _threadRepo.DeleteAnswerAsync(answerId);

        return;
    }
}
