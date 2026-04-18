using AnswerDay1Asp.Net.Models;
using Microsoft.AspNetCore.Mvc;

namespace AnswerDay1Asp.Net.Controllers
{
    public class StudentController:Controller
    {
        public IActionResult index()
        {
            StudentBL students= new StudentBL();
            List<Student> stdS= students.GetAll();

            return View("index", stdS);


        }

    }
}
