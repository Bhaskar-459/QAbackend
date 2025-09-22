using Microsoft.AspNetCore.Mvc;
using BussinessLayer.Contracts;
using DataAccessLayer.Models;
using AutoMapper;
using BussinessLayer.DTOs;
using Shared.Enums;
using ControllerLayer.ApiResponse;

namespace ControllerLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QAThreadController : ControllerBase
{
    private readonly IThreadServices _qaThreadServices;
    private readonly IMapper _mapper;

    public QAThreadController(IThreadServices qaThreadServices, IMapper mapper)
    {
        _qaThreadServices = qaThreadServices;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllThreads()
    {
        var threads = await _qaThreadServices.GetAllThreadsAsync();
        return Ok(ApiResponse<IEnumerable<QAThread>>.CreateSuccess(threads, "Threads retrieved successfully"));
    }

    [HttpPost]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> CreateThread([FromBody] QAThreadDTO threadDto)
    {
        var thread = _mapper.Map<QAThread>(threadDto);
        var AskedById = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        var role = HttpContext.Request.Headers["Role"].FirstOrDefault();
        Console.WriteLine("AskedById: " + AskedById);
        var createdThread = await _qaThreadServices.CreateThreadAsync(thread.Question, AskedById);
        return Ok(ApiResponse<QAThread>.CreateSuccess(createdThread, "Thread created successfully"));
    }

    [HttpPost("{threadId}/answer")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> AddAnswer(int threadId, [FromBody] AnswerDTO answerDto)
    {
        var answer = _mapper.Map<Answer>(answerDto);
        var AnsweredById = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _qaThreadServices.AddAnswerAsync(threadId, answer, AnsweredById);
        return Ok(ApiResponse<string>.CreateSuccess("Answer added successfully"));
    }

    [HttpGet("GetAllAnswers/{threadId}")]
    [AuthorizationFilter([UserRole.Unregistered, UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> GetThreadByThreadId(int threadId)
    {
        var answers = await _qaThreadServices.GetThreadByIdAsync(threadId);
        return Ok(ApiResponse<QAThread>.CreateSuccess(answers, "Answers retrieved successfully"));
    }

    [HttpPut("EditQuestion/{threadId}")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> EditQuestion(int threadId, [FromBody] QuestionDTO Question)
    {
        var UserId = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _qaThreadServices.UpdateThreadAsync(threadId, Question.Question, UserId);
        return Ok(ApiResponse<string>.CreateSuccess("Question updated successfully"));
    }

    [HttpPut("EditAnswer/{answerId}")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> EditAnswer(int answerId, [FromBody] AnswerDTO answerDto)
    {
        var UserId = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _qaThreadServices.UpdateAnswerAsync(answerId, answerDto.Response, UserId);
        return Ok(ApiResponse<string>.CreateSuccess("Answer updated successfully"));
    }

    [HttpPut("EndThread/{threadId}")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> EndedThread(int threadId)
    {
        var UserId = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _qaThreadServices.EndThreadAsync(threadId, UserId);
        return Ok(ApiResponse<string>.CreateSuccess("Thread ended successfully"));
    }

    [HttpDelete("DeleteThread/{threadId}")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> DeleteThread(int threadId)
    {
        var UserId = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _qaThreadServices.DeleteThreadAsync(threadId, UserId);
        return Ok(ApiResponse<string>.CreateSuccess("Thread deleted successfully"));
    }

    [HttpDelete("DeleteAnswer/{answerId}")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> DeleteAnswer(int answerId)
    {
        var UserId = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _qaThreadServices.DeleteAnswerAsync(answerId, UserId);
        return Ok(ApiResponse<string>.CreateSuccess("Answer deleted successfully"));
    }
    
} 