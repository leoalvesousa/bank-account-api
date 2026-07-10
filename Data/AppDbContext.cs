using BankAccountApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BankAccountApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.HolderName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.AccountNumber)
                .HasMaxLength(4)
                .IsRequired();

            entity.Property(a => a.Balance)
                .HasPrecision(18, 2);

            entity.Property(a => a.CreatedAt)
                .IsRequired();
        });
    }
}
