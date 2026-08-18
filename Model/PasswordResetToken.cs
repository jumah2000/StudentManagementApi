namespace StudentManagementAPI.Model;

public class PasswordResetToken
{
    public int Id { get; set; } 
    public int StudentId { get; set; } 
    public string Token { get; set; } 
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; } 
    public DateTime? UsedAt { get; set; } 
    public DateTime CreatedAt { get; set; }
}