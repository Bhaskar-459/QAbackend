using DataAccessLayer.Models;
using Shared.Enums;

namespace DataAccessLayer.Contracts
{
    public interface IQAThreadRepo
    {
        Task<IEnumerable<QAThread>> GetAllThreadsAsync();
        Task<QAThread> GetThreadByIdAsync(int id);

        Task<Answer> GetAnswerByIdAsync(int id);

        Task AddThreadAsync(QAThread thread);
        Task UpdateThreadAsync(int threadId, string Question, int UserId, UserRole userRole);
        Task AddAnswerAsync(int threadId, Answer answer, int AnsweredById);

        Task UpdateAnswerAsync(int answerId, string Response, int UserId, UserRole userRole);

        Task EndThreadAsync(QAThread thread);
        Task DeleteThreadAsync(int threadId);

        Task DeleteAnswerAsync(int answerId);
    }
}