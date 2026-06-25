using art.Models;
using Microsoft.AspNetCore.Mvc;

namespace art.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        // Show Login Page
        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        // Handle Login
        [HttpPost]
        public IActionResult AdminLogin(AdminLoginModel model)
        {
            // ADMIN LOGIN
            if (model.Username == "admin" &&
                model.Password == "1234")
            {
                HttpContext.Session.SetString("UserName", "Admin");
                HttpContext.Session.SetString("Role", "Admin");

                return RedirectToAction("Index", "Home");
            }

            // MANAGER LOGIN
            if (model.Username == "manager" &&
                model.Password == "12345")
            {
                HttpContext.Session.SetString("UserName", "Manager");
                HttpContext.Session.SetString("Role", "Manager");

                return RedirectToAction("Index", "Home");
            }

            // STAFF LOGIN
            var staff = _context.Staffs.FirstOrDefault(x =>
                x.Username == model.Username &&
                x.Password == model.Password);

            if (staff != null)
            {
                HttpContext.Session.SetString("UserName", staff.Name);
                HttpContext.Session.SetString("Role", "Staff");

                return RedirectToAction("Index", "Home");
            }

            // STUDENT LOGIN
            var student = _context.Students.FirstOrDefault(x =>
                x.Username == model.Username &&
                x.Password == model.Password);

            if (student != null)
            {
                HttpContext.Session.SetInt32("StudentId", student.Id);

                HttpContext.Session.SetString("UserName", student.Name);
                HttpContext.Session.SetString("Role", "Student");

                return RedirectToAction("Index", "Home");
            }

            // INVALID LOGIN
            ViewBag.Message = "Invalid Username or Password";

            return View(model);
        }
        public IActionResult AdminDashboard()
        {
            ViewBag.Students = _context.Students.Count();
            ViewBag.Staff = _context.Staffs.Count();
            ViewBag.Competitions = _context.Competitions.Count();

            return View();
        }

        // LIST
        public IActionResult StaffIndex(string searchString)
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

        // CREATE (GET)
        public IActionResult StaffCreate()
        {
            return View();
        }

        // CREATE (POST)
        [HttpPost]

        public IActionResult StaffCreate(Staff staff)
        {
            _context.Staffs.Add(staff);
            _context.SaveChanges();
            return RedirectToAction("StaffIndex");
        }

        // EDIT (GET)
        public IActionResult StaffEdit(int id)
        {
            var staff = _context.Staffs.Find(id);

            if (staff == null)
                return NotFound();

            return View(staff);
        }

        // EDIT (POST)
        [HttpPost]
        public IActionResult StaffEdit(Staff staff)
        {
            _context.Staffs.Update(staff);
            _context.SaveChanges();

            return RedirectToAction("StaffIndex");
        }

        // DELETE
        public IActionResult StaffDelete(int id)
        {
            var staff = _context.Staffs.Find(id);
            _context.Staffs.Remove(staff);
            _context.SaveChanges();
            return RedirectToAction("StaffIndex");
        }

        public IActionResult StudentIndex(string searchString)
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

        public IActionResult StudentCreate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult StudentCreate(Student Student)
        {
            _context.Students.Add(Student);
            _context.SaveChanges();
            return RedirectToAction("StudentIndex");
        }

        public IActionResult StudentEdit(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        public IActionResult StudentEdit(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();

            return RedirectToAction("StudentIndex");
        }

        public IActionResult StudentDelete(int id)
        {
            var student = _context.Students.Find(id);
            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction("StudentIndex");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }


    }
}

