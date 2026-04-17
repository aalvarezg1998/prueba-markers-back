using LoanSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanSystem.Infrastructure.Persistence;

public class LoanDbContext : DbContext
{
    public LoanDbContext(DbContextOptions<LoanDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Loan> Loans => Set<Loan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(255)
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(u => u.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasColumnName("role")
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.Property(u => u.UpdatedAt)
                .HasColumnName("updated_at");

            entity.HasMany(u => u.Loans)
                .WithOne(l => l.User)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable("loans");

            entity.HasKey(l => l.Id);

            entity.Property(l => l.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            entity.Property(l => l.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            entity.Property(l => l.Amount)
                .HasColumnName("amount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(l => l.TermMonths)
                .HasColumnName("term_months")
                .IsRequired();

            entity.Property(l => l.Purpose)
                .HasColumnName("purpose")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(l => l.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(l => l.RequestedAt)
                .HasColumnName("requested_at")
                .IsRequired();

            entity.Property(l => l.ProcessedAt)
                .HasColumnName("processed_at");

            entity.Property(l => l.ProcessedByUserId)
                .HasColumnName("processed_by_user_id");

            entity.Property(l => l.RejectionReason)
                .HasColumnName("rejection_reason")
                .HasMaxLength(500);

            entity.HasIndex(l => l.UserId);
            entity.HasIndex(l => l.Status);
            entity.HasIndex(l => l.RequestedAt);

            entity.HasOne(l => l.ProcessedByUser)
                .WithMany()
                .HasForeignKey(l => l.ProcessedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
