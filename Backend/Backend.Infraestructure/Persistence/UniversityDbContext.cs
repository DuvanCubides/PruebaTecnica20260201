using Backend.Application.Domain.Models;
using Backend.Application.Domain.Models.Common;
using Backend.Application.Domain.Models.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Infraestructure.Persistence
{
    public class UniversityDbContext : IdentityDbContext<ApplicationUser>
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options) { }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<Entity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedBy = "system";
                        entry.Entity.CreatedDate = DateTime.Now;
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedDate = DateTime.Now;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Student>()
                        .HasOne(s => s.User)
                        .WithOne()
                        .HasForeignKey<Student>(s => s.UserId);

            modelBuilder.Entity<Classe>()
                        .HasOne(sq => sq.Subject)
                        .WithMany(q => q.Classes)
                        .HasForeignKey(sq => sq.SubjectId);
            modelBuilder.Entity<Classe>()
                        .HasOne(sq => sq.Teacher)
                        .WithMany(q => q.Classes)
                        .HasForeignKey(sq => sq.TeacherId);

            modelBuilder.Entity<Classroom>()
                        .HasOne(sq => sq.Class)
                        .WithMany(q => q.Classrooms)
                        .HasForeignKey(sq => sq.ClassId);

            modelBuilder.Entity<Classroom>()
                        .HasOne(sq => sq.Student)
                        .WithMany(q => q.Classrooms)
                        .HasForeignKey(sq => sq.StudentId);

            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(Entity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(Entity.IsActive))
                        .HasDefaultValue(true);
                }
            }
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
    }
}
