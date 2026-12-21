using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StudentAPIbussinssLayer;
using StudentAPIdataAccessLayer;
using System.Diagnostics.Eventing.Reader;
namespace MyFirstRestAPI2.NewFolder
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {

        [HttpPost("UploadImage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var UploadedDirectory = @"D:\UploadedImages";
            var FileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var FilePath = Path.Combine(UploadedDirectory, FileName);

            if (!Directory.Exists(UploadedDirectory))
            {
                Directory.CreateDirectory(UploadedDirectory);
            }
            using (var stream = new FileStream(FilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return Ok(new { FilePath });


        }


        [HttpGet("GetImage/{fileName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public IActionResult GetImage(string FileName)
        {
            var UploadedDirectory = @"D:\UploadedImages";
            var FilePath = Path.Combine(UploadedDirectory, FileName);

            if (!System.IO.File.Exists(FilePath))
            {
                return NotFound("File not found.");
            }

            var Image = System.IO.File.OpenRead(FilePath);
            var MimeType = GetMimeType(FilePath);

            return File(Image, MimeType);
        }

        private string GetMimeType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                default:
                    return "application/octet-stream";
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentDTO>> GetAllStudent()
        {
            List<StudentDTO> studentList = StudentAPIbussinssLayer.Student.GetAllStudents();
            if (studentList.Count == 0)
            {
                return NotFound("No availbe Data");
            }

            return Ok(studentList);
        }

        [HttpGet("Passed" , Name = "GetPassedStudent")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<StudentDTO> GetPassedStudent()
        {
             var PassedStudent = StudentAPIbussinssLayer.Student.GetPassedStudent();
            if(PassedStudent.Count == 0)
            {
                return NotFound("Request Can not be found");
            }
            return Ok(PassedStudent);
        }

        [HttpGet("Avg")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
       
        public ActionResult<double> GetAvg()
        {
            double? Avg = StudentAPIbussinssLayer.Student.GetAvg();

            if(Avg == null )
            {
                return NotFound("Not Found");
            }

            return Ok(Avg);
        }


        [HttpGet("{id}" , Name = "GetStudentbyID")]

        //Establish Documatation Info
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        
        public ActionResult<StudentDTO> GetStudentByID(int id)
        {
            if(id < 0)
            {
                return BadRequest($"No Valid Data for id {id} ");
            }

            var Student = StudentAPIbussinssLayer.Student.GetStudentbyID(id);

            if(Student == null) 
                return NotFound("Not FOUND");


            
            return Ok(Student.SDTO);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]

       public ActionResult<Student> AddNewStudent(StudentDTO StudentDTO)
        {
            if (StudentDTO == null || string.IsNullOrEmpty(StudentDTO.Name) || StudentDTO.Grade < 0 || StudentDTO.Age < 10)
            {
                return BadRequest("Invalid Data for this Student");
            }

            StudentAPIbussinssLayer.Student Student = new StudentAPIbussinssLayer.Student(new StudentDTO(StudentDTO.Id, StudentDTO.Name, StudentDTO.Age, StudentDTO.Grade));

            if (!Student.Save())
            {
                return BadRequest("Failed to add student.");
            }

            StudentDTO.Id = Student.ID;

            return CreatedAtRoute(
                "GetStudentbyID",
                new { id = StudentDTO.Id },
                StudentDTO);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        

        public ActionResult<StudentDTO> UpdateStudent(int id ,StudentDTO UpdatedStudent)
        {
            if(id <= 0)
            {
                return BadRequest("Invalid ID for this Student");
            }

            if (UpdatedStudent == null || string.IsNullOrEmpty(UpdatedStudent.Name) || UpdatedStudent.Grade < 0 || UpdatedStudent.Age < 10)
            {
                return BadRequest("Invalid Data for this Student");
            }

            StudentAPIbussinssLayer.Student? student = StudentAPIbussinssLayer.Student.GetStudentbyID(id);

           if(student == null)
            {
                 return BadRequest("Invalid Data for this Student");
            }

            student.Name = UpdatedStudent.Name;
            student.Age = UpdatedStudent.Age;
            student.Grade = UpdatedStudent.Grade;

            student.Save();

            return Ok(student.SDTO); 
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult DeleteStudent(int id)
        {
            if(id <= 0)
            {
                return BadRequest("Invalid ID ");
            }

            
            if(StudentAPIbussinssLayer.Student.Delete(id))
            {
                return Ok("Delete done");
            }
            return NotFound("Not found");

        }

        //        [HttpDelete("{StudentID:int}")]

        //        [ProducesResponseType(StatusCodes.Status200OK)]
        //        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //        public ActionResult DeleteStudent(int StudentID)
        //        {
        //            if(StudentID <=0)
        //            {
        //                return BadRequest($"Not Accepted ID {StudentID} ");
        //            }

        //            var Student = DataSimulationcs.StudentSimulation.FirstOrDefault(s => s.Id == StudentID);

        //            if(Student == null)
        //            {
        //                return NotFound("Student Not Found");
        //            }

        //            DataSimulationcs.StudentSimulation.Remove(Student);
        //            return NoContent();
        //        }

        //        [HttpPut("{StudentID}")]
        //        [ProducesResponseType(StatusCodes.Status204NoContent)]
        //        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        //        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //        public IActionResult UpdateStudent(int StudentID , Student UpdatedStudent)
        //        {
        //            if(StudentID <= 0 || UpdatedStudent == null || UpdatedStudent.Age <= 0 || UpdatedStudent.Grade <=0 || string.IsNullOrEmpty(UpdatedStudent.Name))
        //            {
        //                return BadRequest("Invalid Student Data");
        //            }

        //            var Student = DataSimulationcs.StudentSimulation.FirstOrDefault(s => s.Id == StudentID);

        //            if(Student == null)
        //            {
        //                return NotFound("Not Found");
        //            }

        //            Student.Name = UpdatedStudent.Name;
        //            Student.Age = UpdatedStudent.Age;
        //            Student.Grade = UpdatedStudent.Grade;

        //            return NoContent();
        //        }
    }


}
