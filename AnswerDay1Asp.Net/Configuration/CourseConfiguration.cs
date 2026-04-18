using AnswerDay1Asp.Net.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnswerDay1Asp.Net.Configuration
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> C)
        {
          C.HasKey(C => C.Id);


            C.HasOne(C=>C.Department)
                .WithMany(D=>D.Courses)
                .HasForeignKey(C=>C.DepatmentId)
                .OnDelete(DeleteBehavior.Restrict);



        }
    }
}
