using AnswerDay1Asp.Net.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnswerDay1Asp.Net.Configuration
{
    public class StuCrsResConfiguration : IEntityTypeConfiguration<StuCrsRes>
    {
        public void Configure(EntityTypeBuilder<StuCrsRes> SC)
        {
            SC.HasKey(SC => new { SC.StudentId, SC.CourseId });

            SC.Property(SC => SC.Grade);

               



        }
    }

}
