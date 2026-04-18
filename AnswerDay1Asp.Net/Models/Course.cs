namespace AnswerDay1Asp.Net.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Degreee { get; set; }
        public decimal MinDegree { get; set; }


        public int? DepatmentId { get; set; }

        public Department? Department { get; set; }

        public List<Teacher> Teachers { get; set; }

    }
}
