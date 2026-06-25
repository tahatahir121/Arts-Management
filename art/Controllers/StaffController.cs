using art.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace art.Controllers
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult StaffDashboard()
        {
            ViewBag.Students = _context.Students.Count();
            ViewBag.Competitions = _context.Competitions.Count();
            ViewBag.Submissions = _context.Submissions.Count();
            return View();
        }

        public IActionResult StudentView(string searchString)
        {
            var students = _context.Students.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s =>
                    s.Name.Contains(searchString) ||
                    s.RollNumber.Contains(searchString) ||
                    s.Course.Contains(searchString));
            }

            return View(students.ToList());
        }

        // LIST + SEARCH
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

        // CREATE
        public IActionResult CompetitionCreate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CompetitionCreate(Competition competition)
        {
            _context.Competitions.Add(competition);
            _context.SaveChanges();

            return RedirectToAction("CompetitionIndex");
        }

        // EDIT
        public IActionResult CompetitionEdit(int id)
        {
            var data = _context.Competitions.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult CompetitionEdit(Competition competition)
        {
            _context.Competitions.Update(competition);
            _context.SaveChanges();

            return RedirectToAction("CompetitionIndex");
        }

        // DELETE
        public IActionResult CompetitionDelete(int id)
        {
            var data = _context.Competitions.Find(id);

            _context.Competitions.Remove(data);
            _context.SaveChanges();

            return RedirectToAction("CompetitionIndex");
        }

        public IActionResult Submissions()
        {
            var data = _context.Submissions
                .Include(x => x.Competition)
                .Include(x => x.Student)
                .ToList();

            return View(data);
        }

        public IActionResult Evaluate(int id)
        {
            var data = _context.Submissions.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult Evaluate(Submission model)
        {
            var data = _context.Submissions.Find(model.Id);

            var competition = _context.Competitions
                .FirstOrDefault(x => x.Id == data.CompetitionId);

            // AUTO DISQUALIFY
            if (data.SubmissionDate > competition.EndDate)
            {
                data.Grade = "Disqualified";
            }
            else
            {
                data.Grade = model.Grade;
            }

            data.PositivePoints = model.PositivePoints;
            data.NegativePoints = model.NegativePoints;
            data.ImprovementAreas = model.ImprovementAreas;

            _context.SaveChanges();

            return RedirectToAction("Submissions");
        }

        public IActionResult AwardIndex()
        {
            var data = _context.Awards
                .Include(x => x.Student)
                .Include(x => x.Competition)
                .ToList();

            return View(data);
        }

        // CREATE
        public IActionResult AwardCreate()
        {
            ViewBag.Students = _context.Students.ToList();
            ViewBag.Competitions = _context.Competitions.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult AwardCreate(Award award)
        {
            _context.Awards.Add(award);
            _context.SaveChanges();

            return RedirectToAction("AwardIndex");
        }

        // LIST + SEARCH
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

        // CREATE
        public IActionResult ExhibitionCreate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ExhibitionCreate(Exhibition exhibition)
        {
            _context.Exhibitions.Add(exhibition);
            _context.SaveChanges();

            return RedirectToAction("ExhibitionIndex");
        }

        // EDIT
        public IActionResult ExhibitionEdit(int id)
        {
            var data = _context.Exhibitions.Find(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult ExhibitionEdit(Exhibition exhibition)
        {
            _context.Exhibitions.Update(exhibition);
            _context.SaveChanges();

            return RedirectToAction("ExhibitionIndex");
        }

        // DELETE
        public IActionResult ExhibitionDelete(int id)
        {
            var data = _context.Exhibitions.Find(id);

            _context.Exhibitions.Remove(data);
            _context.SaveChanges();

            return RedirectToAction("ExhibitionIndex");
        }

        public IActionResult ExIndex()
        {
            var data = _context.ExhibitionEntries
                .Include(x => x.Submission)
                .Include(x => x.Exhibition)
                .ToList();

            return View(data);
        }

        // CREATE
        public IActionResult ExCreate()
        {
            ViewBag.Submissions = _context.Submissions.ToList();
            ViewBag.Exhibitions = _context.Exhibitions.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult ExCreate(ExhibitionEntry entry)
        {
            entry.SentDate = DateTime.Now;

            _context.ExhibitionEntries.Add(entry);
            _context.SaveChanges();

            return RedirectToAction("ExIndex");
        }

        // EDIT
        public IActionResult ExEdit(int id)
        {
            ViewBag.Submissions = _context.Submissions.ToList();
            ViewBag.Exhibitions = _context.Exhibitions.ToList();

            var data = _context.ExhibitionEntries.Find(id);

            return View(data);
        }

        [HttpPost]
        public IActionResult ExEdit(ExhibitionEntry entry)
        {
            _context.ExhibitionEntries.Update(entry);
            _context.SaveChanges();

            return RedirectToAction("ExIndex");
        }

        // DELETE
        public IActionResult ExDelete(int id)
        {
            var data = _context.ExhibitionEntries.Find(id);

            _context.ExhibitionEntries.Remove(data);
            _context.SaveChanges();

            return RedirectToAction("ExIndex");
        }

    }
}
