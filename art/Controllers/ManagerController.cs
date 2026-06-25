using art.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace art.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ManagerController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult ManagerDashboard()
        {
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

        public IActionResult StaffIndex1(string searchString)
        {
            var staff = _context.Staffs.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                staff = staff.Where(s =>
                    s.Name.Contains(searchString) ||
                    s.Username.Contains(searchString) ||
                    s.Subject.Contains(searchString) ||
                    s.Id.ToString().Contains(searchString));
            }

            return View(staff.ToList());
        }

        public IActionResult AwardIndex1()
        {
            var data = _context.Awards
                .Include(x => x.Student)
                .Include(x => x.Competition)
                .ToList();

            return View(data);
        }

        public IActionResult Submissions()
        {
            var data = _context.Submissions
                .Include(x => x.Competition)
                .Include(x => x.Student)
                .ToList();

            return View(data);
        }

        public IActionResult ExIndex()
        {
            var data = _context.ExhibitionEntries
                .Include(x => x.Submission)
                .Include(x => x.Exhibition)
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
    }
}
