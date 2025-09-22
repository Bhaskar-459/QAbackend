using Microsoft.AspNetCore.Mvc;
using BussinessLayer.Contracts;
using AutoMapper;
using Shared.Enums;
using ControllerLayer.ApiResponse;
using DataAccessLayer.Models;
using BussinessLayer.DTOs;



[ApiController]
[Route("api/[controller]")]
[ResultFilter]
public class UserController : ControllerBase
{
    private readonly IUserServices _userServices;
    private readonly IMapper _mapper;
    public UserController(IUserServices userService, IMapper mapper)
    {
        _userServices = userService;
        _mapper = mapper;
    }


    [HttpGet("GetAllUsers")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = (await _userServices.GetAllUsersAsync()).ToList();
        return Ok(ApiResponse<List<User>>.CreateSuccess(users, "Users retrieved successfully"));
    }
    [HttpGet("GetUserDetails")]
    public async Task<IActionResult> GetUserDetails()
    {
        var idHeader = HttpContext.Request.Headers["Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(idHeader) || !int.TryParse(idHeader, out var UserId))
        {
            return BadRequest(ApiResponse<string>.CreateError(errors: new List<string> { "Invalid or missing Id header" }, statusCode: 400));
        }

        var user = await _userServices.GetUserByIdAsync(UserId);
        if (user == null)
        {
            return NotFound(ApiResponse<string>.CreateError(errors: new List<string> { "User not found" }, statusCode: 404));
        }

        return Ok(ApiResponse<User>.CreateSuccess(user, "User details retrieved successfully"));
    }

    [HttpGet("{id}")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _userServices.GetUserByIdAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException("User not found");
        }
        return Ok(ApiResponse<User>.CreateSuccess(user, "User retrieved successfully"));
    }
    [HttpGet("GetMyQuestions")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> GetMyQuestions()
    {
        var idHeader = HttpContext.Request.Headers["Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(idHeader) || !int.TryParse(idHeader, out var UserId))
        {
            return BadRequest(ApiResponse<string>.CreateError(errors: new List<string> { "Invalid or missing Id header" }, statusCode: 400));
        }

        var questions = await _userServices.GetUserQuestionsAsync(UserId);
        return Ok(ApiResponse<IEnumerable<QAThread>>.CreateSuccess(questions, "User questions retrieved successfully"));
    }

    [HttpGet("GetMyAnswers")]
    [AuthorizationFilter([UserRole.User, UserRole.Admin])]
    public async Task<IActionResult> GetMyAnswers()
    {
        var idHeader = HttpContext.Request.Headers["Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(idHeader) || !int.TryParse(idHeader, out var UserId))
        {
            return BadRequest(ApiResponse<string>.CreateError(errors: new List<string> { "Invalid or missing Id header" }, statusCode: 400));
        }

        var answers = await _userServices.GetUserAnswersAsync(UserId);
        return Ok(ApiResponse<IEnumerable<QAThread>>.CreateSuccess(answers, "User answers retrieved successfully"));
    }

    [HttpGet("GetPendingApprovalsForUsers")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> GetPendingApprovalsForUsers()
    {
        var pendingUsers = await _userServices.GetPendingApprovalsForUserAccess();
        return Ok(ApiResponse<IEnumerable<User>>.CreateSuccess(pendingUsers, "Pending user approvals retrieved successfully"));
    }
    [HttpGet("GetPendingApprovalsForAdmins")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> GetPendingApprovalsForAdmins()
    {
        var pendingAdmins = await _userServices.GetPendingApprovalsForAdminAccess();
        return Ok(ApiResponse<IEnumerable<User>>.CreateSuccess(pendingAdmins, "Pending admin approvals retrieved successfully"));
    }

    [HttpGet("GetPendingApprovalsForPostAccess")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> GetPendingApprovalsForPostAccess()
    {
        var pendingUsers = await _userServices.GetPendingApprovalsForPostAccess();
        return Ok(ApiResponse<IEnumerable<User>>.CreateSuccess(pendingUsers, "Pending post access approvals retrieved successfully"));
    }

    [HttpPut("approveForPostAccess/{userId}")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> ApproveForPostAccess(int userId, [FromBody
    ] ApproveReqDTO approveRequest)
    {
        var adminId = HttpContext.Request.Headers["Id"].FirstOrDefault();
        await _userServices.UpdateUserPostAccessAsync(userId, int.Parse(adminId), approveRequest.IsApproved);
        return Ok(ApiResponse<string>.CreateSuccess("Post access approval status updated successfully"));
    }

    [HttpPut("applyForPostAccess")]
    [AuthorizationFilter([UserRole.User])]
    public async Task<IActionResult> ApplyForPostAccess()
    {
        var userId = HttpContext.Request.Headers["Id"].FirstOrDefault();
        await _userServices.ApplyForPostAccessAsync(int.Parse(userId));
        return Ok(ApiResponse<string>.CreateSuccess("Applied for post access successfully"));
    }

    [HttpPut("approveForUser/{userId}")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> ApproveForUser(int userId, [FromBody] ApproveReqDTO approveRequest)
    {
        var adminId = HttpContext.Request.Headers["Id"].FirstOrDefault();
        await _userServices.UpdateUserApprovalAsync(userId, int.Parse(adminId), approveRequest.IsApproved);
        return Ok(ApiResponse<string>.CreateSuccess("User approval status updated successfully"));
    }

    [HttpPut("applyForAdmin")]
    [AuthorizationFilter([UserRole.User])]
    public async Task<IActionResult> ApplyForAdmin()
    {
        var adminId = HttpContext.Request.Headers["Id"].FirstOrDefault();
        await _userServices.ApplyForAdminAsync(int.Parse(adminId));
        return Ok(ApiResponse<string>.CreateSuccess("Applied for admin role successfully"));
    }

    [HttpPut("approveForAdmin/{adminId}")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> ApproveForAdmin(int adminId, [FromBody] ApproveReqDTO approveRequest)
    {
        var adminIdHeader = HttpContext.Request.Headers["Id"].FirstOrDefault();
        await _userServices.UpdateAdminApprovalAsync(adminId, int.Parse(adminIdHeader), approveRequest.IsApproved);
        return Ok("Admin approval status updated successfully");
    }
    
    [HttpDelete("DeleteUser/{userId}")]
    [AuthorizationFilter([UserRole.Admin])]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var AdminId = int.TryParse(HttpContext.Request.Headers["Id"].FirstOrDefault(), out var id) ? id : 0;
        await _userServices.DeleteUserAsync(userId, AdminId);
        return Ok(ApiResponse<string>.CreateSuccess("User deleted successfully"));
    }
}