namespace DTOs;

public class StudentDTO
{
    public enum enMode { addnew = 1 , update =2 }

    public enMode _Mode { get; set; } 
    public StudentDTO(int id, string? name, int age, string? email, double grade)
    {
        this.Id = id;
        this.Name = name;
        this.Age = age;
        this.Email = email;
        this.Grade = grade;
    }
    public int Id { get; set; }
    public string? Name { get; set; }="";
    public int Age { get; set; }
    public string? Email { get; set; }="";

    public double Grade { get; set; }   
}
