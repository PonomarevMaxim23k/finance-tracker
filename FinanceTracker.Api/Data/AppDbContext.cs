using FinanceTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ExpenseItem> ExpenseItems => Set<ExpenseItem>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Category>().Property(c=>c.Name).IsRequired().HasMaxLength(100);
            b.Entity<Category>().Property(c => c.MonthlyBudget).HasPrecision(18, 2);

            b.Entity<ExpenseItem>().Property(i => i.Name).IsRequired().HasMaxLength(100);
            b.Entity<ExpenseItem>()
                .HasOne(i => i.Category).WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
            b.Entity<Transaction>().Property(t => t.Comment).HasMaxLength(200);
            b.Entity<Transaction>()
                .HasOne(t => t.ExpenseItem).WithMany(i => i.Transactions)
                .HasForeignKey(t => t.ExpenseItemId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Transaction>().HasIndex(t => t.Date);
        }
    }
}
