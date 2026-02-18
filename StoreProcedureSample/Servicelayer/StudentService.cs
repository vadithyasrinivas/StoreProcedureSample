using StoreProcedureSample.Models;
using System.Data;
using Microsoft.Data.SqlClient;
namespace StoreProcedureSample.Servicelayer
{

        public class StudentService

        {

            private readonly string _connectionString;

            public StudentService(IConfiguration configuration)

            {

                _connectionString = configuration.GetConnectionString("DefaultConnection");

            }

            // ✅ INSERT

            public async Task InsertStudentAsync(Student student)

            {

                using SqlConnection con = new SqlConnection(_connectionString);

                using SqlCommand cmd = new SqlCommand("sp_InsertStudent", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentName", student.StudentName);

                cmd.Parameters.AddWithValue("@StudentCourse", student.StudentCourse);

                cmd.Parameters.AddWithValue("@StudentAge", student.StudentAge);

                await con.OpenAsync();

                await cmd.ExecuteNonQueryAsync();

            }

            // ✅ GET ALL

            public async Task<List<Student>> GetAllStudentsAsync()

            {

                List<Student> students = new List<Student>();

                using SqlConnection con = new SqlConnection(_connectionString);

                using SqlCommand cmd = new SqlCommand("sp_GetAllStudents", con);

                cmd.CommandType = CommandType.StoredProcedure;

                await con.OpenAsync();

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())

                {

                    students.Add(new Student

                    {

                        StudentId = Convert.ToInt32(reader["StudentId"]),

                        StudentName = reader["StudentName"].ToString(),

                        StudentCourse = reader["StudentCourse"].ToString(),

                        StudentAge = Convert.ToInt32(reader["StudentAge"])

                    });

                }

                return students;

            }

            // ✅ GET BY ID

            public async Task<Student?> GetStudentByIdAsync(int id)

            {

                Student student = null;

                using SqlConnection con = new SqlConnection(_connectionString);

                using SqlCommand cmd = new SqlCommand("sp_GetStudentById", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentId", id);

                await con.OpenAsync();

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())

                {

                    student = new Student

                    {

                        StudentId = Convert.ToInt32(reader["StudentId"]),

                        StudentName = reader["StudentName"].ToString(),

                        StudentCourse = reader["StudentCourse"].ToString(),

                        StudentAge = Convert.ToInt32(reader["StudentAge"])

                    };

                }

                return student;

            }

            // ✅ UPDATE

            public async Task UpdateStudentAsync(Student student)

            {

                using SqlConnection con = new SqlConnection(_connectionString);

                using SqlCommand cmd = new SqlCommand("sp_UpdateStudent", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentId", student.StudentId);

                cmd.Parameters.AddWithValue("@StudentName", student.StudentName);

                cmd.Parameters.AddWithValue("@StudentCourse", student.StudentCourse);

                cmd.Parameters.AddWithValue("@StudentAge", student.StudentAge);

                await con.OpenAsync();

                await cmd.ExecuteNonQueryAsync();

            }

            // ✅ DELETE

            public async Task DeleteStudentAsync(int id)

            {

                using SqlConnection con = new SqlConnection(_connectionString);

                using SqlCommand cmd = new SqlCommand("sp_DeleteStudent", con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentId", id);

                await con.OpenAsync();

                await cmd.ExecuteNonQueryAsync();

            }

        }

}
