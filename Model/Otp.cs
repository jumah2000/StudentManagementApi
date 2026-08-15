namespace StudentManagementAPI.Model;

public class Otp
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string OtpCode { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}