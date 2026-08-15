namespace StudentManagementAPI.Model;

public class AuditLog
{
    public int Id { get; set; }
    public int? StudentId { get; set; }
    public string Action { get; set; }
    public string Status { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}