using DapperDemo.Models;
using DapperDemo.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Student : ControllerBase
    {
        private readonly IStudentRepo _studentRepo;
        public Student(IStudentRepo studentRepo)
        {
            _studentRepo = studentRepo;
        }
        [HttpGet]
        public IActionResult GetStudnets()
        {
            return Ok(_studentRepo.GetAllStudents());
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_studentRepo.GetStudentById(id)); 
        }
        [HttpPost]
        public IActionResult Post(DapperDemo.Models.Student student)
        {
            _studentRepo.AddStudent(student);
            return CreatedAtAction(nameof(GetById), student);   
        }
        [HttpPut]
        public IActionResult Update(DapperDemo.Models.Student student)
        {
           
            return Ok(_studentRepo.UpdateStudent(student));
        }
        [HttpDelete]
        public IActionResult Delete(int id) {
        return Ok(_studentRepo.DeleteStudent(id));  
        }
    }
}
