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
        public ActionResult<IEnumerable<StudentDTO>> GetStudents()
        {
            var students = CollegeRepository.Students.Select(s => new StudentDTO()
            {
                Id = s.Id,
                StudentName = s.StudentName,
                Email = s.Email,
                Address = s.Address
            });
            return Ok(students);
        }

        // GET api/<CollegeAppController>/5
        [HttpGet("{id:int}", Name = "GetStudentById")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public ActionResult<StudentDTO> GetStudent(int id)
        {
            if(id <= 0)
                return BadRequest();
            
            var student = CollegeRepository.Students.FirstOrDefault(x => x.Id == id);
            if (student == null)
                return NotFound($"Student with Id: {id} not found!");

            var studentDTO = new StudentDTO()
            {
                Id = student.Id,
                StudentName = student.StudentName,
                Email = student.Email,
                Address = student.Address
            };

            return Ok(studentDTO);
        }

        // GET api/<CollegeAppController>/5
        [HttpGet("{name:alpha}", Name = "GetStudentByName")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public ActionResult<StudentDTO> GetStudent(string name)
        {
            if(name == null || String.IsNullOrEmpty(name))
                return BadRequest();
            var student = CollegeRepository.Students.FirstOrDefault(x => x.StudentName == name);
            if (student == null)
                return NotFound($"Student with name '{name}' not found!");

            var studentDTO = new StudentDTO()
            {
                Id = student.Id,
                StudentName = student.StudentName,
                Email = student.Email,
                Address = student.Address
            };

            return Ok(studentDTO);
        }

        // POST api/<CollegeAppController>
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<StudentDTO> AddStudent([FromBody] StudentDTO model)
        {
            if(model== null) return BadRequest();
            //if(!ModelState.IsValid)
            //    return BadRequest(ModelState);

            int newId = CollegeRepository.Students.LastOrDefault().Id + 1;
            var student = new Student()
            {
                Id = newId,
                StudentName = model.StudentName,
                Email = model.Email,
                Address = model.Address
            };

            CollegeRepository.Students.Add(student);
            model.Id = newId;
            return CreatedAtRoute("GetStudentById", new { Id = model.Id }, model);
        }

        // PUT api/<CollegeAppController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CollegeAppController>/5
        [HttpDelete("{id:int}")]
        public ActionResult<StudentDTO> DeleteStudent(int id)
        {
            var student = CollegeRepository.Students.Where(n => n.Id == id).FirstOrDefault();
            if (student != null)
            {
                CollegeRepository.Students.Remove(student);
                return Ok(student);
            }
            return NotFound();
        }
    }
}
