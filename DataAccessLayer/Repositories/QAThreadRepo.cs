using DataAccessLayer.Contracts;
using DataAccessLayer.Models;
using DataAccessLayer.Data;
using Shared.Enums;
using Microsoft.EntityFrameworkCore;

public class QAThreadRepo : IQAThreadRepo
{
    private readonly QADbContext _context;

    public QAThreadRepo(QADbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<QAThread>> GetAllThreadsAsync()
    {
        return await _context.QAThreads
            .Include(t => t.AskedBy)
            .Include(t => t.Answers)
                .ThenInclude(a => a.AnsweredBy)
            .ToListAsync();
    }

    public async Task<QAThread> GetThreadByIdAsync(int id)
    {
        var Thread = await _context.QAThreads
            .Include(t => t.AskedBy)
            .Include(t => t.Answers)
                .ThenInclude(a => a.AnsweredBy)
            .FirstOrDefaultAsync(t => t.Id == id);

        return Thread;
    }

    public async Task<Answer> GetAnswerByIdAsync(int id)
    {
        return await _context.Answers
            .Include(a => a.AnsweredBy)
            .Include(a => a.Thread)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddThreadAsync(QAThread thread)
    {
        _context.QAThreads.Add(thread);
        await _context.SaveChangesAsync();
    }

    public async Task AddAnswerAsync(int threadId, Answer answer, int AnsweredById)
    {
        var thread = await _context.QAThreads.FindAsync(threadId);
        if (thread != null)
        {
            answer.QAThreadId = threadId;
            answer.AnsweredById = AnsweredById;
            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateThreadAsync(int threadId, string Question, int UserId, UserRole userRole)
    {
        var existingThread = await _context.QAThreads.FindAsync(threadId);
        if (existingThread != null && (existingThread.AskedById == UserId || userRole == UserRole.Admin))
        {
            existingThread.Question = Question;
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAnswerAsync(int answerId, string Response, int UserId, UserRole userRole)
    {
        var existingAnswer = await _context.Answers.FindAsync(answerId);
        if (existingAnswer != null && (existingAnswer.AnsweredById == UserId || userRole == UserRole.Admin))
        {
            existingAnswer.Response = Response;
            await _context.SaveChangesAsync();
        }
    }

    public async Task EndThreadAsync(QAThread thread)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteThreadAsync(int threadId)
    {
        var thread = await _context.QAThreads.FindAsync(threadId);
        if (thread != null)
        {
            _context.QAThreads.Remove(thread);
            await _context.SaveChangesAsync();
        }
    }
    
    public async Task DeleteAnswerAsync(int answerId)
    {
        var answer = await _context.Answers.FindAsync(answerId);
        if (answer != null)
        {
            _context.Answers.Remove(answer);
            await _context.SaveChangesAsync();
        }
    }
}