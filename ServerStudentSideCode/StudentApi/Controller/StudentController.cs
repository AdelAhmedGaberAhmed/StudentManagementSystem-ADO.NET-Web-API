using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudentAPIBusinessLayer;
using DTOs;

 [ApiController]
 [Route("api/Students")]
public class StudentController : Controller
{
    private StudentDTO.enMode  _Mode { get; set; } = StudentDTO.enMode.addnew;


    [HttpGet("All")]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<StudentDTO>> GetStudents()
    {
        var students = Student.GetStudents();

        if (students == null || students.Count == 0)
        {
            return NotFound("No students found.");
        }
        
        return Ok(students);
    }  


    [HttpGet("{id}", Name = "GetStudentById")]
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<IEnumerable<Student>> GetStudent(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid student ID. ID must be greater than zero.");
        }

        var student  = Student.GetStudentById(id);
        
        if (student == null)
        {
            return NotFound("No Student found with the provided ID.");
        }
       
            
        return Ok(student);
    }


    [HttpGet("Passed")]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public ActionResult<IEnumerable<StudentDTO>> GetPassedStudents()
    {
        var passedStudents = Student.GetPassedStudents();

        if (passedStudents == null || passedStudents.Count == 0)
        {
            return NotFound("No passed students found.");
        }

        return Ok(passedStudents);
    }
    

    [HttpGet("AvgGrade")]
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public ActionResult <double> GetAverageGrade()
    {
        var averageGrade = Student.GetAverageGrade();

        if (averageGrade == 0.0)
        {
            return NotFound("No students found to calculate the average grade.");
        }

        return Ok(averageGrade);
    }


    [HttpPost("AddStudent")]

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult <StudentDTO> AddStudent(StudentDTO newStudent)
    {
        if (newStudent == null)
        {
            return BadRequest("Student data is null.");
        }

        _Mode = StudentDTO.enMode.addnew;

        // Generate a new ID for the student
        int newId = Student.AddStudent(newStudent);

        if (newId <= 0)
        {
            return BadRequest("Failed to generate a new ID for the student.");
        }

        return CreatedAtRoute("GetStudentById", new { id = newStudent.Id } , newStudent);
    }


    [HttpDelete("{id}", Name = "DeleteStudent")]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    
    public ActionResult<StudentDTO> DeleteStudent(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid student ID. ID must be greater than zero.");
        }
        _Mode = StudentDTO.enMode.delete;

        var existingStudent = Student.GetStudentById(id);

        if (existingStudent == null)
        {
            return NotFound("No Student found with the provided ID.");
        }

        bool deleteResult = Student.DeleteStudent(id);
        if (!deleteResult)
        {
            return BadRequest("Failed to delete the student.");
        }
        return Ok($"Student with ID {id} has been deleted successfully.");
        
    }


    [HttpPut("{id}", Name = "UpdateStudent")]
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<StudentDTO> UpdateStudent(int id, StudentDTO updatedStudent)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid student ID. ID must be greater than zero.");
        }

        if (updatedStudent == null)
        {
            return BadRequest("Student data is null.");
        }
        _Mode = StudentDTO.enMode.update;

        bool updateResult = Student.UpdateStudent(id, updatedStudent);

        if (!updateResult)  
        {
            return BadRequest("Failed to update the student.");
        }


        return Ok(updatedStudent);
    }


    

}