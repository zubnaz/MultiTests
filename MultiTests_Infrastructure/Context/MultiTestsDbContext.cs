using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MultiTests_Domain.Entities;

namespace MultiTests_Infrastructure.Context;

public class MultiTestsDbContext : IdentityDbContext<UserEntity, IdentityRole<Guid>, Guid>
{
    public DbSet<TestEntity> Tests { get; set; }
    public MultiTestsDbContext(DbContextOptions<MultiTestsDbContext> options) : base(options)
    {
    }

    override protected void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<UserEntity>()
            .HasMany(u => u.OwnTests)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId);
        builder.Entity<UserEntity>()
            .HasMany(u => u.UserPassedTest)
            .WithOne(ut => ut.User)
            .HasForeignKey(ut => ut.UserId);

        builder.Entity<TestEntity>()
            .HasMany(t => t.Questions)
            .WithOne(q => q.Test)
            .HasForeignKey(q => q.TestId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TestEntity>()
            .HasMany(t => t.UserPassedTest)
            .WithOne(ut => ut.Test)
            .HasForeignKey(ut => ut.TestId);

        builder.Entity<QuestionEntity>()
            .HasMany(q => q.Answers)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserPassedTestEntity>()
            .HasKey(up => new {up.UserId, up.TestId});
    }
}
