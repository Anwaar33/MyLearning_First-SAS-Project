using Microsoft.AspNetCore.Mvc;
using MyLearning.IRepository;
using MyLearning.Models;

namespace MyLearning.Controllers
{
    public class StudentController : Controller
    {
		private readonly IStudentRepository _studentRepository;

		public StudentController(IStudentRepository repo)
		{
			_studentRepository = repo;
		}
		public IActionResult Index()
        {
			var students = _studentRepository.GetAll();
			return View(students);
        }

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(Student student)
		{
			if (ModelState.IsValid)
			{
				_studentRepository.Insert(student);
				return RedirectToAction("Index");
			}
			return View(student);
		}

		public IActionResult Edit(int id)
		{
			var student = _studentRepository.GetAll().FirstOrDefault(x => x.Id == id);
			if (student == null)
				return NotFound();

			return View(student);
		}

		
		[HttpPost]
		public IActionResult Edit(Student student)
		{
			if (ModelState.IsValid)
			{
				_studentRepository.Update(student); 
				return RedirectToAction("Index");
			}
			return View(student);
		}

		public IActionResult Delete(int id)
		{
			_studentRepository.Delete(id);
			return RedirectToAction("Index");
		}



	}
}
