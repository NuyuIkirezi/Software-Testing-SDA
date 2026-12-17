using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SDAConstructionManagementSystem.Models;

namespace SDAConstructionManagementSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ProjectMaterial> ProjectMaterials => Set<ProjectMaterial>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IdentityRole>(entity =>
        {
            entity.Property(role => role.Id).HasMaxLength(128);
            entity.Property(role => role.Name).HasMaxLength(256);
            entity.Property(role => role.NormalizedName).HasMaxLength(256);
            entity.Property(role => role.ConcurrencyStamp).HasMaxLength(128);
        });

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.Id).HasMaxLength(128);
            entity.Property(user => user.UserName).HasMaxLength(256);
            entity.Property(user => user.NormalizedUserName).HasMaxLength(256);
            entity.Property(user => user.Email).HasMaxLength(256);
            entity.Property(user => user.NormalizedEmail).HasMaxLength(256);
            entity.Property(user => user.SecurityStamp).HasMaxLength(128);
            entity.Property(user => user.ConcurrencyStamp).HasMaxLength(128);
        });

        modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
        {
            entity.Property(claim => claim.RoleId).HasMaxLength(128);
        });

        modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
        {
            entity.Property(claim => claim.UserId).HasMaxLength(128);
        });

        modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.Property(login => login.UserId).HasMaxLength(128);
        });

        modelBuilder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.Property(role => role.UserId).HasMaxLength(128);
            entity.Property(role => role.RoleId).HasMaxLength(128);
        });

        modelBuilder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.Property(token => token.UserId).HasMaxLength(128);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.Property(project => project.Name).HasMaxLength(150).IsRequired();
            entity.Property(project => project.Location).HasMaxLength(200).IsRequired();
            entity.Property(project => project.Status).HasMaxLength(30).IsRequired();
            entity.Property(project => project.ManagerName).HasMaxLength(120);
            entity.HasIndex(project => project.Name).IsUnique();
        });

        modelBuilder.Entity<Budget>(entity =>
        {
            entity.Property(budget => budget.Amount).HasPrecision(18, 2);
            entity.HasOne(budget => budget.Project)
                .WithMany(project => project.Budgets)
                .HasForeignKey(budget => budget.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.Property(expense => expense.Amount).HasPrecision(18, 2);
            entity.Property(expense => expense.Category).HasMaxLength(80).IsRequired();
            entity.HasOne(expense => expense.Project)
                .WithMany(project => project.Expenses)
                .HasForeignKey(expense => expense.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.Property(material => material.Name).HasMaxLength(120).IsRequired();
            entity.Property(material => material.Unit).HasMaxLength(30).IsRequired();
            entity.Property(material => material.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(material => material.Name).IsUnique();
        });

        modelBuilder.Entity<ProjectMaterial>(entity =>
        {
            entity.HasKey(projectMaterial => new { projectMaterial.ProjectId, projectMaterial.MaterialId });
            entity.Property(projectMaterial => projectMaterial.Quantity).HasPrecision(18, 3);
            entity.HasOne(projectMaterial => projectMaterial.Project)
                .WithMany(project => project.ProjectMaterials)
                .HasForeignKey(projectMaterial => projectMaterial.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(projectMaterial => projectMaterial.Material)
                .WithMany(material => material.ProjectMaterials)
                .HasForeignKey(projectMaterial => projectMaterial.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
