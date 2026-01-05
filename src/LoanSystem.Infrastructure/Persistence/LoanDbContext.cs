using LoanSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanSystem.Infrastructure.Persistence;

/// <summary>
/// Contexto de base de datos para el sistema de préstamos
/// </summary>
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

        // Configuración de User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            
            entity.HasKey(u => u.Id);
            
            entity.Property(u => u.Id)
                .HasColumnName("id")
                .ValueGeneratedNever(); // Usamos Guid generado en el dominio
            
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

            // Relación con Loans
            entity.HasMany(u => u.Loans)
                .WithOne(l => l.User)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de Loan
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable("loans");
            
            entity.HasKey(l => l.Id);
            
            entity.Property(l => l.Id)
                .HasColumnName("id")
                .ValueGeneratedNever(); // Usamos Guid generado en el dominio
            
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

            // Índices para mejorar rendimiento
            entity.HasIndex(l => l.UserId);
            entity.HasIndex(l => l.Status);
            entity.HasIndex(l => l.RequestedAt);

            // Relación con User (quien procesó el préstamo)
            entity.HasOne(l => l.ProcessedByUser)
                .WithMany()
                .HasForeignKey(l => l.ProcessedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Datos de prueba (seed data)
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Usuario Admin
        var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var adminUser = User.Create(
            "admin@loansystem.com",
            "$2a$11$YourHashedPasswordHere", // Placeholder - se reemplazará en la migración
            "System Administrator",
            Domain.Enums.UserRole.Admin
        );
        
        // Usuario Regular
        var userId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var regularUser = User.Create(
            "user@loansystem.com",
            "$2a$11$YourHashedPasswordHere", // Placeholder - se reemplazará en la migración
            "John Doe",
            Domain.Enums.UserRole.User
        );

        // Nota: No podemos usar los factory methods directamente en seed data
        // porque generan nuevos GUIDs. Usaremos configuración manual.
        
        modelBuilder.Entity<User>().HasData(
            new
            {
                Id = adminId,
                Email = "admin@loansystem.com",
                PasswordHash = "$2a$11$YourHashedPasswordHere",
                FullName = "System Administrator",
                Role = Domain.Enums.UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            },
            new
            {
                Id = userId,
                Email = "user@loansystem.com",
                PasswordHash = "$2a$11$YourHashedPasswordHere",
                FullName = "John Doe",
                Role = Domain.Enums.UserRole.User,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Préstamo de ejemplo
        var loanId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        modelBuilder.Entity<Loan>().HasData(
            new
            {
                Id = loanId,
                UserId = userId,
                Amount = 50000m,
                TermMonths = 24,
                Purpose = "Home renovation and improvement project",
                Status = Domain.Enums.LoanStatus.Pending,
                RequestedAt = DateTime.UtcNow
            }
        );
    }
}
