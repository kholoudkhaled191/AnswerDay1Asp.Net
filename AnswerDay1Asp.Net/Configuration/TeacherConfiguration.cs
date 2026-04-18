using AnswerDay1Asp.Net.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnswerDay1Asp.Net.Configuration
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> T)
        {
            T.HasKey(T => T.Id);
            T.HasOne(T=>T.Department)
                .WithMany(D=>D.Teachers)
                .HasForeignKey(T=>T.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
             T.HasOne(T=>T.Course)
                .WithMany(C=>C.Teachers)
                .HasForeignKey(T=>T.CourseID)
                .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
