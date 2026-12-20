using Microsoft.Data.SqlClient;
using System.Data;
namespace StudentAPIdataAccessLayer
{

    public class StudentDTO
    {

        public StudentDTO(int ID, string Name, int Age, int Grade)
        {
            this.Id = ID;
            this.Name = Name;
            this.Age = Age;
            this.Grade = Grade;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Grade { get; set; }
    }
    public class StudentData
    {
        public static string ConnectionString =
    "Server=DESKTOP-FHODFCK\\SQLEXPRESS;Database=StudentsDB;Integrated Security=True;TrustServerCertificate=True;";



        public static List<StudentDTO> GetAllStudent()
        {
            var StudentsList = new List<StudentDTO>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_GetAllStudents", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentsList.Add(new StudentDTO
                                (
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Name")),
                                reader.GetInt32(reader.GetOrdinal("Age")),
                                reader.GetInt32(reader.GetOrdinal("Grade"))
                                ));
                        }
                    }

                    return StudentsList;
                }
            }
        }
        public static List<StudentDTO> GetPassedStudents()
        {
            var StudentsList = new List<StudentDTO>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_GetPassedStudents", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentsList.Add(new StudentDTO
                                (
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Name")),
                                reader.GetInt32(reader.GetOrdinal("Age")),
                                reader.GetInt32(reader.GetOrdinal("Grade"))
                                ));
                        }
                    }

                    return StudentsList;
                }
            }
        }

        public static double? GetAvg()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAverageGrade", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    connection.Open();

                    object Result = command.ExecuteScalar();

                    if (Result == null || Result == DBNull.Value)
                        return null;

                    return Convert.ToDouble(Result);
                }
            }
        }

        public static StudentDTO? GetStudentByID(int id)
        {
            using (SqlConnection  conn = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStudentById", conn))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@StudentId", id);

                    conn.Open();
                    using SqlDataReader reader = command.ExecuteReader();
                    if (!reader.Read())
                        return null;

                    int IDOrindal = reader.GetOrdinal("Id");
                    int NameOridnal = reader.GetOrdinal("Name");
                    int AgeOrdinal = reader.GetOrdinal("Age");
                    int GradeOrdinal = reader.GetOrdinal("Grade");

                    return new StudentDTO(
                    reader.GetInt32(IDOrindal),
                    reader.GetString(NameOridnal),
                    reader.GetInt32(AgeOrdinal),
                    reader.GetInt32(GradeOrdinal)
                );
                    
                }
            }
        }
        public static int AddNewStudent(StudentDTO SDTO)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddStudent", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = SDTO.Name;
                    command.Parameters.Add("@Age", SqlDbType.Int).Value = SDTO.Age;
                    command.Parameters.Add("@Grade", SqlDbType.Int).Value = SDTO.Grade;

                    command.Parameters.Add("@NewStudentId", SqlDbType.Int).Direction =
                        ParameterDirection.Output;

                    connection.Open();

                    command.ExecuteNonQuery();

                    return Convert.ToInt32(
                        command.Parameters["@NewStudentId"].Value
                    );
                }
            }
        }

        public static bool UpdateStudent(StudentDTO SDTO)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateStudent", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = SDTO.Id;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = SDTO.Name;
                command.Parameters.Add("@Age", SqlDbType.Int).Value = SDTO.Age;
                command.Parameters.Add("@Grade", SqlDbType.Int).Value = SDTO.Grade;

                connection.Open();

                int RowsAffected = command.ExecuteNonQuery();

                return RowsAffected > 0;
            }
        }

        public static bool DeleteStudent(int StudentId)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteStudent", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@StudentId", SqlDbType.Int).Value = StudentId;

                connection.Open();

                int RowsAffected = command.ExecuteNonQuery();

                return (RowsAffected > 0);
            }
        }
    }
}