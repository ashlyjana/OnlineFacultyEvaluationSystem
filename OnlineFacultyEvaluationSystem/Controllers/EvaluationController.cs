using Microsoft.AspNetCore.Mvc;
using OnlineFacultyEvaluationSystem.Models;
using OnlineFacultyEvaluationSystem.Data;
using TeachersEvaluationSystem.Data;

namespace TeachersEvaluationSystem.Controllers
{
    public class EvaluationController : Controller
    {
        private readonly ApplicationDbContext _db;

        public EvaluationController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Create()
        {
            ViewBag.Teachers = _db.Teachers.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();
            return View(_db.Questionnaires.ToList());
        }

        [HttpPost]
        public IActionResult Create(int teacherId, int subjectId, int[] questionnaireIds, int[] ratings)
        {
            var eval = new Evaluation
            {
                TeacherId = teacherId,
                SubjectId = subjectId,
                DateEvaluated = DateTime.Now
            };

            _db.Evaluations.Add(eval);
            _db.SaveChanges();

            for (int i = 0; i < questionnaireIds.Length; i++)
            {
                _db.EvaluationItems.Add(new EvaluationItem
                {
                    EvaluationId = eval.Id,
                    QuestionnaireId = questionnaireIds[i],
                    Rating = ratings[i]
                });
            }

            _db.SaveChanges();
            return RedirectToAction("Success");
        }

        public IActionResult Success() => View();
    }
}
