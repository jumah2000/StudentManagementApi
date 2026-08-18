using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Model;

namespace StudentManagementAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base( options)
    {
        
    }
    
    public DbSet<Student> Students { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Otp> Otps { get; set; }
    public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .HasIndex(x => x.Email)
            .IsUnique();
        
        modelBuilder.Entity<Otp>()
            .HasOne<Student>()
            .WithMany()
            .HasForeignKey(x => x.StudentId);
        
        modelBuilder.Entity<AuditLog>()
            .HasOne<Student>()
            .WithMany()
            .HasForeignKey(x => x.StudentId);
        
    }
}