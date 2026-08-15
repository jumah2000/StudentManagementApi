using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthRepository authRepository) : ControllerBase
{
    private readonly IAuthRepository _authRepository = authRepository;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request) =>
        Ok(await _authRepository.RegisterAsync(request));
    
    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request) =>
        Ok(await _authRepository.VerifyOtpAsync(request));
        
}