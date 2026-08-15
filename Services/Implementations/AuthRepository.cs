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

    public AuthRepository(IEmailRepository emailRepository, AppDbContext appDbContext, ILogger<AuthRepository> logger)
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
           var existinguser = await _appDbContext.Students.AnyAsync(x => x.Email == request.Email);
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
           await _appDbContext.SaveChangesAsync(); // ← newStudent.Id is now set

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
         //  await _emailRepository.SendWelcome(newStudent.Email!, $"{newStudent.FirstName} {newStudent.LastName}", otpCode);

           return new ApiResponse()
           {
               ResponseCode = "00",
               ResponseMessage = "Registration successful. Please check your email to verify your account.",
               Data = null
           };
        }
        catch (Exception ex)
        {
            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred during registration: " + ex.Message,
                Data = null
            };
        }

    }

    public async Task<ApiResponse> LoginAsync(LoginRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponse> ChangePasswordAsync(ChangePasswordRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<ApiResponse> VerifyOtpAsync(VerifyOtpRequest request)
    {
        try
        {
            var student = await _appDbContext.Students.FirstOrDefaultAsync(x => x.Email == request.Email);
            if (student == null)
            {
                return new ApiResponse
                {
                    ResponseCode = "99",
                    ResponseMessage = "User not found",
                };
            }
           
            //Get the latest unused otp if it is not used 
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
                     Description = "OTP verification failed because the otp has expired",
                     CreatedAt = DateTime.UtcNow
                });

                await _appDbContext.SaveChangesAsync();
                return new ApiResponse
                {
                    ResponseCode = "99",
                    ResponseMessage = "OTP has expired",
                };
            }
            // Check if the OTP code matches
            if (otp.OtpCode != request.OtpCode)
            {
                //Create Audit log 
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
                };
            }
            
            //Otp is valid 
            otp.IsUsed = true;
            
            //Record when the opt was verified
            otp.VerifiedAt = DateTime.UtcNow;
           
            //updating student that they are active and verified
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
            };

        }
        catch (Exception ex)
        {
            return new ApiResponse()
            {
                ResponseCode = "55",
                ResponseMessage = "An error occurred during OTP verification: " + ex.Message,
            };
        }
    }

    public async Task<ApiResponse> ResendOtp(ResentOtpRequest request)
    {
        throw new NotImplementedException();
    }
}