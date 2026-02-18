using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StoreProcedureSample.Models;
using StoreProcedureSample.Servicelayer;

namespace StoreProcedureSample.Controllers
{
    [ApiController]

    [Route("api/[controller]")]

    public class StudentsController : ControllerBase

    {

        private readonly StudentService _studentService;

        public StudentsController(StudentService studentService)

        {

            _studentService = studentService;

        }

        [HttpGet]

        public async Task<IActionResult> GetAll()

        {

            return Ok(await _studentService.GetAllStudentsAsync());

        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)

        {

            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null) return NotFound();

            return Ok(student);

        }

        [HttpPost]

        public async Task<IActionResult> Create(Student student)

        {

            await _studentService.InsertStudentAsync(student);

            return Ok("Inserted Successfully");

        }

        [HttpPut]

        public async Task<IActionResult> Update(Student student)

        {

            await _studentService.UpdateStudentAsync(student);

            return Ok("Updated Successfully");

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)

        {

            await _studentService.DeleteStudentAsync(id);

            return Ok("Deleted Successfully");

        }

    }


}
