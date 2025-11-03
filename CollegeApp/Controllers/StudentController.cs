using CollegeApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CollegeApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        // GET: api/<CollegeAppController>
        [HttpGet]
        [Route("All", Name = "GetAllStudent")]
        public ActionResult<IEnumerable<Student>> GetStudents()
        {
            return Ok(CollegeRepository.Students);
        }

        // GET api/<CollegeAppController>/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public ActionResult<Student> GetStudent(int id)
        {
            if(id <= 0)
                return BadRequest();
            
            var student = CollegeRepository.Students.FirstOrDefault(x => x.Id == id);
            if (student == null)
                return NotFound($"Student with Id: {id} not found!");

            return Ok(student);
        }

        // GET api/<CollegeAppController>/5
        [HttpGet("{name:alpha}", Name = "GetStudentByName")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public ActionResult<Student> GetStudent(string name)
        {
            if(name == null || String.IsNullOrEmpty(name))
                return BadRequest();
            var student = CollegeRepository.Students.FirstOrDefault(x => x.StudentName == name);
            if (student == null)
                return NotFound($"Student with name '{name}' not found!");

            return Ok(student);
        }

        // POST api/<CollegeAppController>
        [HttpPost]
        public void AddStudent([FromBody] string value)
        {
        }

        // PUT api/<CollegeAppController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CollegeAppController>/5
        [HttpDelete("{id:int}")]
        public ActionResult DeleteStudent(int id)
        {
            var student = CollegeRepository.Students.Where(n => n.Id == id).FirstOrDefault();
            if (student != null)
            {
                CollegeRepository.Students.Remove(student);
                return Ok();
            }
            return NotFound();
        }
    }
}
