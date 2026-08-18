using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.DTOs.Responses;
using StudentManagementAPI.Helper;
using StudentManagementAPI.Model;
using StudentManagementAPI.Services.Interfaces;
using LoginRequest = StudentManagementAPI.DTOs.Requests.LoginRequest;
using RegisterRequest = StudentManagementAPI.DTOs.Requests.RegisterRequest;

namespace StudentManagementAPI.Services.Implementations;

public class AuthRepository : IAuthRepository
{
    private readonly IEmailRepository _emailRepository;
    private readonly AppDbContext _appDbContext;
    private readonly ILogger<AuthRepository> _logger;

    public AuthRepository(
        IEmailRepository emailRepository,
        AppDbContext appDbContext,
        ILogger<AuthRepository> logger)
    {
        _emailRepository = emailRepository;
        _appDbContext = appDbContext;
        _logger = logger;
    }

    public async Task<ApiResponse> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Check if the email already exists in the database 
            var existinguser = await _appDbContext.Students
                .AnyAsync(x => x.Email == request.Email);

            if (existinguser)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Email already exists",
                    Data = null
                };
            }

            // Student registration 
            var newStudent = new Student()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = utils.EncryptPassword(request.Password),
                IsVerified = false,
                IsActive = false,
                CreatedAt = DateTime.UtcNow
            };

            // Save student first so EF Core generates the autoincrement Id 
            await _appDbContext.Students.AddAsync(newStudent);
            await _appDbContext.SaveChangesAsync();

            // OTP generation 
            var otpCode = utils.GenerateOtp();

            var otp = new Otp()
            {
                StudentId = newStudent.Id,
                OtpCode = otpCode,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _appDbContext.Otps.AddAsync(otp);

            // Audit log 
            await _appDbContext.AuditLogs.AddAsync(new AuditLog()
            {
                StudentId = newStudent.Id,
                Action = "Registration",
                Status = "Success",
                Description = "User registered successfully",
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();

            // Send welcome email with OTP 
            await _emailRepository.SendWelcome(
                newStudent.Email!,
                $"{newStudent.FirstName} {newStudent.LastName}",
                otpCode);

            return new ApiResponse()
            {
                ResponseCode = "00",
                ResponseMessage = "Registration successful. Please check your email to verify your account.",
                Data = null
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during registration");

            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred during registration",
                Data = null
            };
        }
    }

    public async Task<ApiResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            // Check if the student exists 
            var student = await _appDbContext.Students
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (student == null)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Invalid email or password",
                    Data = null
                };
            }

            // Check if the password is correct 
            var passwordValid = utils.VerifyPassword(
                request.Password,
                student.PasswordHash!);

            if (!passwordValid)
            {
                await _appDbContext.AuditLogs.AddAsync(new AuditLog()
                {
                    StudentId = student.Id,
                    Action = "Login",
                    Status = "Failed",
                    Description = "Login failed because the password is incorrect",
                    CreatedAt = DateTime.UtcNow
                });

                await _appDbContext.SaveChangesAsync();

                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Invalid email or password",
                    Data = null
                };
            }

            // Check if the account has been verified 
            if (!student.IsVerified)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Please verify your email before logging in",
                    Data = null
                };
            }

            // Check if the account is active 
            if (!student.IsActive)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Your account is not active",
                    Data = null
                };
            }

            // Update last login time 
            student.LastLoginAt = DateTime.UtcNow;

            // Create audit log 
            await _appDbContext.AuditLogs.AddAsync(new AuditLog()
            {
                StudentId = student.Id,
                Action = "Login",
                Status = "Success",
                Description = "User logged in successfully",
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();

            return new ApiResponse()
            {
                ResponseCode = "00",
                ResponseMessage = "Login successful",
                Data = new
                {
                    student.Id,
                    student.FirstName,
                    student.LastName,
                    student.Email,
                    student.IsVerified,
                    student.IsActive,
                    student.LastLoginAt
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during login");

            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred during login",
                Data = null
            };
        }
    }

    public async Task<ApiResponse> ChangePasswordAsync(ChangePasswordRequest request)
    {
        try
        {
            // Check if the student exists 
            var student = await _appDbContext.Students
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (student == null)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "User not found",
                    Data = null
                };
            }

            // Check if the old password is correct 
            var oldPasswordValid = utils.VerifyPassword(
                request.OldPassword,
                student.PasswordHash!);

            if (!oldPasswordValid)
            {
                await _appDbContext.AuditLogs.AddAsync(new AuditLog()
                {
                    StudentId = student.Id,
                    Action = "Change Password",
                    Status = "Failed",
                    Description = "Password change failed because the old password is incorrect",
                    CreatedAt = DateTime.UtcNow
                });

                await _appDbContext.SaveChangesAsync();

                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Old password is incorrect",
                    Data = null
                };
            }

            // Check if the new password is the same as the old password 
            if (utils.VerifyPassword(request.NewPassword, student.PasswordHash!))
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "New password cannot be the same as the old password",
                    Data = null
                };
            }

            // Encrypt the new password 
            student.PasswordHash = utils.EncryptPassword(request.NewPassword);

            // Create audit log 
            await _appDbContext.AuditLogs.AddAsync(new AuditLog()
            {
                StudentId = student.Id,
                Action = "Change Password",
                Status = "Success",
                Description = "Password changed successfully",
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();

            return new ApiResponse()
            {
                ResponseCode = "00",
                ResponseMessage = "Password changed successfully",
                Data = null
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while changing password");

            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred while changing password",
                Data = null
            };
        }
    }

    public async Task<ApiResponse> VerifyOtpAsync(VerifyOtpRequest request)
    {
        try
        {
            var student = await _appDbContext.Students
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (student == null)
            {
                return new ApiResponse
                {
                    ResponseCode = "99",
                    ResponseMessage = "User not found",
                    Data = null
                };
            }

            // Get the latest unused otp if it is not used 
            var otp = await _appDbContext.Otps
                .Where(x => x.StudentId == student.Id && !x.IsUsed)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null)
            {
                return new ApiResponse
                {
                    ResponseCode = "99",
                    ResponseMessage = "OTP not found or already used",
                    Data = null
                };
            }

            // Check if the Otp has expired 
            if (DateTime.UtcNow > otp.ExpiresAt)
            {
                otp.IsUsed = true;

                // Create audit log 
                await _appDbContext.AuditLogs.AddAsync(new AuditLog
                {
                    StudentId = student.Id,
                    Action = "OTP Expired",
                    Status = "Failed",
                    Description = "OTP verification failed because the OTP has expired",
                    CreatedAt = DateTime.UtcNow
                });

                await _appDbContext.SaveChangesAsync();

                return new ApiResponse
                {
                    ResponseCode = "99",
                    ResponseMessage = "OTP has expired",
                    Data = null
                };
            }

            // Check if the OTP code matches 
            if (otp.OtpCode != request.OtpCode)
            {
                // Create Audit log 
                await _appDbContext.AuditLogs.AddAsync(new AuditLog()
                {
                    StudentId = student.Id,
                    Action = "OTP Verification Failed",
                    Status = "Failed",
                    Description = "OTP verification failed because the OTP code is incorrect",
                    CreatedAt = DateTime.UtcNow
                });

                await _appDbContext.SaveChangesAsync();

                return new ApiResponse
                {
                    ResponseCode = "99",
                    ResponseMessage = "OTP verification failed",
                    Data = null
                };
            }

            // OTP is valid 
            otp.IsUsed = true;

            // Record when the OTP was verified 
            otp.VerifiedAt = DateTime.UtcNow;

            // Updating student that they are active and verified 
            student.IsVerified = true;
            student.IsActive = true;

            await _appDbContext.AuditLogs.AddAsync(new AuditLog
            {
                StudentId = student.Id,
                Action = "OTP Verification Successful",
                Status = "Success",
                Description = "OTP verification successful",
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();

            return new ApiResponse
            {
                ResponseCode = "00",
                ResponseMessage = "OTP verification successful, Your account is now active",
                Data = null
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during OTP verification");

            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred during OTP verification",
                Data = null
            };
        }
    }

    public async Task<ApiResponse> ResendOtp(ResentOtpRequest request)
    {
        try
        {
            // Check if the student exists 
            var student = await _appDbContext.Students
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (student == null)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "User not found",
                    Data = null
                };
            }

            // Check if the student has already verified their account 
            if (student.IsVerified)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Account has already been verified",
                    Data = null
                };
            }

            // Mark previous unused OTPs as used 
            var previousOtps = await _appDbContext.Otps
                .Where(x => x.StudentId == student.Id && !x.IsUsed)
                .ToListAsync();

            foreach (var previousOtp in previousOtps)
            {
                previousOtp.IsUsed = true;
            }

            // Generate a new OTP 
            var otpCode = utils.GenerateOtp();

            var otp = new Otp()
            {
                StudentId = student.Id,
                OtpCode = otpCode,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _appDbContext.Otps.AddAsync(otp);

            // Create audit log 
            await _appDbContext.AuditLogs.AddAsync(new AuditLog()
            {
                StudentId = student.Id,
                Action = "Resend OTP",
                Status = "Success",
                Description = "New OTP generated successfully",
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();

            // Send the new OTP 
            await _emailRepository.SendResendOtp(
                student.Email!,
                $"{student.FirstName} {student.LastName}",
                otpCode);

            return new ApiResponse()
            {
                ResponseCode = "00",
                ResponseMessage = "New OTP has been sent to your email",
                Data = null
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while resending OTP");

            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred while resending OTP",
                Data = null
            };
        }
    }

    public async Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        try
        {
            // Check if the student exists
            var student = await _appDbContext.Students
                .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (student == null)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "User not found",
                    Data = null
                };
            }

            // Check if the account has been verified
            if (!student.IsVerified)
            {
                return new ApiResponse()
                {
                    ResponseCode = "99",
                    ResponseMessage = "Please verify your email before resetting your password",
                    Data = null
                };
            }

            // Mark previous unused reset tokens as used
            var previousTokens = await _appDbContext.PasswordResetTokens
                .Where(x => x.StudentId == student.Id && !x.IsUsed)
                .ToListAsync();

            foreach (var previousToken in previousTokens)
            {
                previousToken.IsUsed = true;
            }

            // Generate password reset token
            var resetToken = Guid.NewGuid().ToString("N");

            var passwordResetToken = new PasswordResetToken()
            {
                StudentId = student.Id,
                Token = resetToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _appDbContext.PasswordResetTokens.AddAsync(passwordResetToken);

            // Create audit log
            await _appDbContext.AuditLogs.AddAsync(new AuditLog()
            {
                StudentId = student.Id,
                Action = "Forgot Password",
                Status = "Success",
                Description = "Password reset token generated successfully",
                CreatedAt = DateTime.UtcNow
            });

            await _appDbContext.SaveChangesAsync();

            // Create password reset link
            var resetLink =
                $"https://localhost:5001/reset-password?token={resetToken}&email={student.Email}";

            // Send password reset email 
            await _emailRepository.SendPasswordReset(
                student.Email!,
                $"{student.FirstName} {student.LastName}",
                resetLink,
                15);

            return new ApiResponse()
            {
                ResponseCode = "00",
                ResponseMessage = "Password reset link has been sent to your email",
                Data = null
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during forgot password");

            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred while processing forgot password",
                Data = null
            };
        }
    }
}
 
