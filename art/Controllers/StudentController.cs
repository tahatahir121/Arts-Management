using art.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace art.Controllers
{
    public class StudentController : Controller
    {

        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult StudentDashboard()
        {
            return View();
        }

        public IActionResult Upload()
        {
            ViewBag.Competitions = _context.Competitions.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Upload(Submission model, IFormFile ImageFile)
        {
            // 1. GET LOGGED IN STUDENT
            var studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
                return RedirectToAction("StudentLogin");

            model.StudentId = studentId.Value;

            // 2. IMAGE UPLOAD
            string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);

            string path = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot/images", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }

            model.ImagePath = "/images/" + fileName;

            // 3. SYSTEM VALUES
            model.SubmissionDate = DateTime.Now;

            // 4. DEFAULT VALUES (IMPORTANT FIX)
            model.Grade = "Pending";
            model.PositivePoints = "";
            model.NegativePoints = "";
            model.ImprovementAreas = "";

            // 5. SAVE
            _context.Submissions.Add(model);
            _context.SaveChanges();

            return RedirectToAction("MySubmissions");
        }

        public IActionResult MySubmissions()
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");

            var data = _context.Submissions
                .Where(x => x.StudentId == studentId)
                .ToList();

            return View(data);
        }

        public IActionResult Upcoming()
        {
            var today = DateTime.Now;

            var data = _context.Competitions
                .Where(c => c.EndDate >= today)
                .ToList();

            return View(data);
        }

        public IActionResult CompetitionIndex(string searchString)
        {
            var competitions = _context.Competitions.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                competitions = competitions.Where(c =>
                    c.CompetitionName.Contains(searchString));
            }

            return View(competitions.ToList());
        }

        public IActionResult AwardIndex1()
        {
            var data = _context.Awards
                .Include(x => x.Student)
                .Include(x => x.Competition)
                .ToList();

            return View(data);
        }

        public IActionResult ExhibitionIndex(string searchString)
        {
            var data = _context.Exhibitions.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                data = data.Where(x =>
                    x.ExhibitionName.Contains(searchString) ||
                    x.Location.Contains(searchString));
            }

            return View(data.ToList());
        }

        public IActionResult ExIndex()
        {
            var data = _context.ExhibitionEntries
                .Include(x => x.Submission)
                .Include(x => x.Exhibition)
                .ToList();

            return View(data);
        }
    }
}
