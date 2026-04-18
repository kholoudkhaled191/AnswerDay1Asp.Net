using AnswerDay1Asp.Net.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnswerDay1Asp.Net.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> S)
        {
            S.HasKey(S => S.Id);
            S.HasOne(S=>S.Department)
                .WithMany(D=>D.Students)
                .HasForeignKey(S=>S.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
