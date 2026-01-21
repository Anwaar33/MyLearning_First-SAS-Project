using MyLearning.Models;

namespace MyLearning.IRepository
{
    public interface IStudentRepository
    {
		List<Student> GetAll();
		void Insert(Student student);
		void Update(Student student);
		void Delete(int id);
	}
}
