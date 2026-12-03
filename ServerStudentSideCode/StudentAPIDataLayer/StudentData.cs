using System.Text;
using System.Data;
using System;
using Microsoft.Data.SqlClient;
using DTOs;

namespace StudentAPIDataLayer;



public class StudentData
{
    static public List<StudentDTO> GetStudents()
    {
        try
        {

            List<StudentDTO> StudentsList = new List<StudentDTO>();
        
            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("Sp_GetAllStudents", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                        StudentsList.Add(new StudentDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")), // Id
                                reader.GetString(reader.GetOrdinal("Name")), // Name
                                reader.GetInt32(reader.GetOrdinal("Age")), // Age
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")), // Email
                                reader.GetDouble(reader.GetOrdinal("Grade"))  // Grade
                            ));
                        }
                    }
                }
            }
            return StudentsList;

        }
        
         catch (Exception ex  )
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
        }
        
        return null;
    }

    static public List<StudentDTO> GetPassedStudents()
    {
        try
        {
            var passedStudents = new List<StudentDTO>();

            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("SP_GetPassedStudents", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            passedStudents.Add(new StudentDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")), // Id
                                reader.GetString(reader.GetOrdinal("Name")), // Name
                                reader.GetInt32(reader.GetOrdinal("Age")), // Age
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")), // Email
                                reader.GetDouble(reader.GetOrdinal("Grade"))  // Grade
                            ));
                        }
                    }
                }
            }

            return passedStudents;
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
        }

        return null;
    }

    static public double GetAverageGrade()
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAverageGrade", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    object result = command.ExecuteScalar();
                    if (result != null && double.TryParse(result.ToString(), out double averageGrade))
                    {
                        return averageGrade;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
        }

        return 0.0; // Return a default value in case of an error
    }

    static public StudentDTO GetStudentByID(int id)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStudentByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StudentId", id);
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new StudentDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")), // Id
                                reader.GetString(reader.GetOrdinal("Name")), // Name
                                reader.GetInt32(reader.GetOrdinal("Age")), // Age
                                reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")), // Email
                                reader.GetDouble(reader.GetOrdinal("Grade"))  // Grade
                            );
                        }
                    }
                }
            }

     
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
            // Console.WriteLine(ex.ToString());
            // throw;
        }

        return null;
    }   

    static public int AddStudent(StudentDTO newStudent)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("SP_AddStudent", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Name", newStudent.Name);
                    command.Parameters.AddWithValue("@Age", newStudent.Age);
                    command.Parameters.AddWithValue("@Grade", newStudent.Grade);
                    command.Parameters.AddWithValue("@Email", newStudent.Email ?? (object)DBNull.Value);
                    var outputIdParam = new SqlParameter("@NewStudentId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputIdParam);


                    connection.Open();

                    command.ExecuteNonQuery();

                    return (int)outputIdParam.Value ; // Return the ID of the newly added student
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
            // Console.WriteLine(ex.ToString());
            // throw;
        }

        return -1; // Return -1 if there was an error adding the student
    }


    static public bool UpdateStudent(StudentDTO updatedStudent)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateStudent", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StudentId", updatedStudent.Id);
                    command.Parameters.AddWithValue("@Name", updatedStudent.Name);
                    command.Parameters.AddWithValue("@Age", updatedStudent.Age);
                    command.Parameters.AddWithValue("@Grade", updatedStudent.Grade);
                    command.Parameters.AddWithValue("@Email", updatedStudent.Email ?? (object)DBNull.Value);



                     command.Parameters.Add("@RowsAffected", SqlDbType.Int).Direction = ParameterDirection.Output;

                        connection.Open();

                        command.ExecuteNonQuery();

                        int rowsAffected = (int)command.Parameters["@RowsAffected"].Value;

                    return rowsAffected > 0; // Return true if the update was successful
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
            // Console.WriteLine(ex.ToString());
            // throw ;
            
        }

        return false; // Return false if there was an error updating the student
    }

    public static bool DeleteStudent(int id)
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteStudent", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StudentId", id);

                    command.Parameters.Add("@RowsAffected", SqlDbType.Int).Direction = ParameterDirection.Output;

                    connection.Open();

                    command.ExecuteNonQuery();

                    int rowsAffected = (int)command.Parameters["@RowsAffected"].Value;

                    return rowsAffected > 0; // Return true if the deletion was successful
                }
            }
        }
        catch (Exception ex)
        {
            // Handle the exception (e.g., log it, rethrow it, etc.)
            // Console.WriteLine(ex.ToString());
            // throw;
        }

        return false; // Return false if there was an error deleting the student
    }


}