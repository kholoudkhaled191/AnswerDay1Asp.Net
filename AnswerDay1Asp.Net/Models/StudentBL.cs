using AnswerDay1Asp.Net.Contexts;

namespace AnswerDay1Asp.Net.Models
{
    public class StudentBL
    {
        SchoolDbContext School = new SchoolDbContext();

        public List<Student> GetAll()
        {
            return School.students.ToList();
        }

        public Student GetById(int id)
        {
            
            return School.students.Find(id);
        }

    }
}
