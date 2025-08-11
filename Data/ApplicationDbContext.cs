using Microsoft.EntityFrameworkCore;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Sandooq> Sandooqs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<Expense> Expenses { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Configure Sandooq relationships
            builder.Entity<Sandooq>()
                .HasOne(s => s.Creator)
                .WithMany(u => u.CreatedSandooqs)
                .HasForeignKey(s => s.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Sandooq>()
                .HasMany(s => s.Members)
                .WithMany(u => u.Sandooqs);

            builder.Entity<Sandooq>()
                .HasMany(s => s.Categories)
                .WithOne(c => c.Sandooq)
                .HasForeignKey(c => c.SandooqId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Sandooq>()
                .HasMany(s => s.Incomes)
                .WithOne(i => i.Sandooq)
                .HasForeignKey(i => i.SandooqId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Sandooq>()
                .HasMany(s => s.Expenses)
                .WithOne(e => e.Sandooq)
                .HasForeignKey(e => e.SandooqId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Income relationships
            builder.Entity<Income>()
                .HasOne(i => i.Category)
                .WithMany()
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Income>()
                .HasOne(i => i.Member)
                .WithMany(u => u.Incomes)
                .HasForeignKey("MemberId")
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Expense relationships
            builder.Entity<Expense>()
                .HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Expense>()
                .HasOne(e => e.Member)
                .WithMany(u => u.Expenses)
                .HasForeignKey("MemberId")
                .OnDelete(DeleteBehavior.Restrict);

            // Configure precision for decimal properties
            builder.Entity<Sandooq>()
                .Property(s => s.MonthlyPayment)
                .HasPrecision(18, 2);

            builder.Entity<Sandooq>()
                .Property(s => s.MaxInvestmentPercentage)
                .HasPrecision(18, 2);

            builder.Entity<Income>()
                .Property(i => i.Amount)
                .HasPrecision(18, 2);

            builder.Entity<Expense>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);
        }
    }
}


