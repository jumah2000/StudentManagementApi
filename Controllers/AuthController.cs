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
 
    [HttpPost("login")] 
    public async Task<IActionResult> Login(LoginRequest request) => 
        Ok(await _authRepository.LoginAsync(request)); 
 
    [HttpPost("verify-otp")] 
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request) => 
        Ok(await _authRepository.VerifyOtpAsync(request)); 
 
    [HttpPost("resend-otp")] 
    public async Task<IActionResult> ResendOtp(ResentOtpRequest request) => 
        Ok(await _authRepository.ResendOtp(request)); 
 
    [HttpPost("change-password")] 
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request) => 
        Ok(await _authRepository.ChangePasswordAsync(request)); 
 
    [HttpPost("forgot-password")] 
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request) => 
        Ok(await _authRepository.ForgotPasswordAsync(request)); 
} 

