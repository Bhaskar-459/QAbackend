using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Models;
using Shared.Enums;

namespace DataAccessLayer.Data
{
    public class QADbContext : DbContext
    {
        public QADbContext(DbContextOptions<QADbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // QAThread relationships
            modelBuilder.Entity<QAThread>()
                .HasOne(q => q.AskedBy)
                .WithMany(u => u.QuestionsAsked)
                .HasForeignKey(q => q.AskedById)
                .OnDelete(DeleteBehavior.Cascade);

            // Answer relationships
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.AnsweredBy)
                .WithMany(u => u.AnswersGiven)
                .HasForeignKey(a => a.AnsweredById)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Thread)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QAThreadId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasDefaultValue(UserRole.Unregistered);

            modelBuilder.Entity<User>()
                .Property(u => u.ApprovalStatusForUser)
                .HasDefaultValue(Status.Pending);
            modelBuilder.Entity<User>()
                .Property(u => u.ApprovalStatusForAdmin)
                .HasDefaultValue(Status.NotApplied);

            modelBuilder.Entity<User>()
                .Property(u => u.WriteAccess)
                .HasDefaultValue(WriteAccess.ReadOnly);

            modelBuilder.Entity<Answer>()
            .Property(a => a.AnsweredById)
            .HasDefaultValue(null);
            modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
}

        // Define your DbSets here
        public DbSet<QAThread> QAThreads { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Answer> Answers { get; set; }
    }
}