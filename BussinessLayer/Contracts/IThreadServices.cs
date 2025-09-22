using DataAccessLayer.Models;

namespace BussinessLayer.Contracts;

public interface IThreadServices
{
    Task<IEnumerable<QAThread>> GetAllThreadsAsync();
    Task<QAThread> GetThreadByIdAsync(int id);
    Task<QAThread> CreateThreadAsync(string Question, int AskedById);
    Task UpdateThreadAsync(int threadId, string Question, int UserId);
    Task AddAnswerAsync(int threadId, Answer answer, int AnsweredById);
    Task UpdateAnswerAsync(int answerId, string Response, int UserId);

    Task EndThreadAsync(int threadId, int UserId);
    Task DeleteThreadAsync(int threadId, int UserId);

    Task DeleteAnswerAsync(int answerId, int UserId);
}