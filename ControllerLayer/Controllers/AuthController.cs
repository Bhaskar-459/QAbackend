using Microsoft.AspNetCore.Mvc;
using BussinessLayer.Contracts;
using AutoMapper;
using BussinessLayer.DTOs;
using DataAccessLayer.Models;

using ControllerLayer.ApiResponse;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserServices _userServices;
    private readonly IMapper _mapper;

    public AuthController(IUserServices userServices, IMapper mapper)
    {
        _userServices = userServices;
        _mapper = mapper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegistrationDTO registrationDto)
    {
        var user = _mapper.Map<User>(registrationDto);
        await _userServices.RegisterUserAsync(user.Username, user.Password);
        return Ok(ApiResponse<string>.CreateSuccess("User registered successfully"));
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDTO loginDto)
    {
        var user = _mapper.Map<UserLoginDTO>(loginDto);
        var token = await _userServices.LoginUserAsync(user.Username, user.Password);
        return Ok(ApiResponse<string>.CreateSuccess(token, "Login successful"));
    }
}
