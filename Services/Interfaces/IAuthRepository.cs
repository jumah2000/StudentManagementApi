using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;
using LoginRequest = StudentManagementAPI.DTOs.Requests.LoginRequest;
using RegisterRequest = StudentManagementAPI.DTOs.Requests.RegisterRequest;

namespace StudentManagementAPI.Services.Interfaces;

public interface IAuthRepository
{
    Task<ApiResponse> RegisterAsync (RegisterRequest request);
    Task<ApiResponse> LoginAsync (LoginRequest request);
    Task<ApiResponse> ChangePasswordAsync (ChangePasswordRequest request);
    Task<ApiResponse> VerifyOtpAsync (VerifyOtpRequest request);
    Task<ApiResponse> ResendOtp (ResentOtpRequest request);
    Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request);
    
}