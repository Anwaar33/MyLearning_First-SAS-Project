
using Microsoft.Data.SqlClient;
using System.Data;
using MyLearning.IRepository;
using MyLearning.Models;

namespace MyLearning.Repository
{
    public class StudentRepository : IStudentRepository
    {
		private readonly string _connectionString;

		public StudentRepository(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("AppConection");
		}

		public List<Student> GetAll()
		{
			List<Student> students = new();

			using SqlConnection con = new(_connectionString);
			using SqlCommand cmd = new("sp_Student_CRUD", con);

			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@Action", "SELECT");

			con.Open();
			using SqlDataReader dr = cmd.ExecuteReader();

			while (dr.Read())
			{
				students.Add(new Student
				{
					Id = Convert.ToInt32(dr["Id"]),
					Name = dr["Name"].ToString(),
					Age = Convert.ToInt32(dr["Age"]),
					Class = dr["Class"].ToString()
				});
			}

			return students;
		}

		public void Insert(Student student)
		{
			using SqlConnection con = new(_connectionString);
			using SqlCommand cmd = new("sp_Student_CRUD", con);

			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@Action", "INSERT");
			cmd.Parameters.AddWithValue("@Name", student.Name);
			cmd.Parameters.AddWithValue("@Age", student.Age);
			cmd.Parameters.AddWithValue("@Class", student.Class);

			con.Open();
			cmd.ExecuteNonQuery();
		}

		public void Update(Student student)
		{
			using SqlConnection con = new(_connectionString);
			using SqlCommand cmd = new("sp_Student_CRUD", con);

			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@Action", "UPDATE");
			cmd.Parameters.AddWithValue("@Id", student.Id);
			cmd.Parameters.AddWithValue("@Name", student.Name);
			cmd.Parameters.AddWithValue("@Age", student.Age);
			cmd.Parameters.AddWithValue("@Class", student.Class);

			con.Open();
			cmd.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using SqlConnection con = new(_connectionString);
			using SqlCommand cmd = new("sp_Student_CRUD", con);

			cmd.CommandType = CommandType.StoredProcedure;
			cmd.Parameters.AddWithValue("@Action", "DELETE");
			cmd.Parameters.AddWithValue("@Id", id);

			con.Open();
			cmd.ExecuteNonQuery();
		}




	}
}
