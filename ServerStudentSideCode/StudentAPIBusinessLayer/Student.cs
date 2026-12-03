namespace StudentAPIBusinessLayer;
using DTOs;
using StudentAPIDataLayer;

public class Student
{

   
    static public List <StudentDTO> GetStudents()
    {
        return StudentData.GetStudents();
    }
    static public List<StudentDTO> GetPassedStudents()
    {
        return StudentData.GetPassedStudents();
    }

    static public double GetAverageGrade()
    {
        return StudentData.GetAverageGrade();
    }

    static public StudentDTO GetStudentById(int id)
    {
        return StudentData.GetStudentByID(id);
    }

    static public int AddStudent(StudentDTO student)
    {
        return StudentData.AddStudent(student);
    }

    static public bool UpdateStudent(int id, StudentDTO updatedStudent)
    {
        var existingStudent = StudentData.GetStudentByID(id);
        if (existingStudent == null)
        {
            return false; // Student not found
        }

        // Update the properties of the existing student with the new values
        existingStudent.Name = updatedStudent.Name;
        existingStudent.Age = updatedStudent.Age;
        existingStudent.Email = updatedStudent.Email;
        existingStudent.Grade = updatedStudent.Grade;

        return StudentData.UpdateStudent(existingStudent);
    }
  
    static public bool DeleteStudent(int id)
    {
        return StudentData.DeleteStudent(id);
    }


}
