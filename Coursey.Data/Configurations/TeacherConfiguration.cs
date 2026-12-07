using Coursey.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Numerics;

namespace Coursey.Data.Configurations
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.HasOne(d => d.User)
                .WithOne(u => u.Teacher)
                .HasForeignKey<Teacher>(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .Property(t => t.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder 
                .Property(t => t.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder
                .Property(t => t.MainSubject)
                .HasMaxLength(100)
                .IsRequired();

            builder
                .Property(t => t.YearsExperience)
                .HasColumnName("Years of Experience")
                .IsRequired();

            builder
                .Property(t => t.Address)
                .HasMaxLength(150);

            builder.HasData(
                new Teacher
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Smith",
                    MainSubject = "Mathematics",
                    YearsExperience = 12,
                    Address = "12 Main Street",
                    Age = 42
                },
                new Teacher
                {
                    Id = 2,
                    FirstName = "Emily",
                    LastName = "Johnson",
                    MainSubject = "Programming",
                    YearsExperience = 8,
                    Address = "25 Oak Avenue",
                    Age = 35
                },
                new Teacher
                {
                    Id = 3,
                    FirstName = "Michael",
                    LastName = "Brown",
                    MainSubject = "Physics",
                    YearsExperience = 20,
                    Address = "8 Green Road",
                    Age = 48
                }
            );
        }
    }
}