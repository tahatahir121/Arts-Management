using art.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace art.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Competitions = _context.Competitions.ToList();

            ViewBag.TotalCompetitions = _context.Competitions.Count();

            // PREVIOUS AWARDS
            ViewBag.Awardees = _context.Awards
                .Include(x => x.Student)
                .Include(x => x.Competition)
                .OrderByDescending(x => x.AwardDate)
                .Take(10)
                .ToList();

            // TOTAL SUBMISSIONS FOR ONGOING
            ViewBag.TotalSubmissions = _context.Submissions
                .Count();

            ViewBag.exhibitions = _context.Exhibitions.ToList();
            ViewBag.Totalexhibitions = _context.Exhibitions.Count();

            return View();
        }

        public IActionResult Competitiones()
        {
            ViewBag.Competitions = _context.Competitions.ToList();

            ViewBag.TotalCompetitions = _context.Competitions.Count();

            // PREVIOUS AWARDS
            ViewBag.Awardees = _context.Awards
                .Include(x => x.Student)
                .Include(x => x.Competition)
                .OrderByDescending(x => x.AwardDate)
                .Take(10)
                .ToList();

            // TOTAL SUBMISSIONS FOR ONGOING
            ViewBag.TotalSubmissions = _context.Submissions
                .Count();

            ViewBag.exhibitions = _context.Exhibitions.ToList();
            ViewBag.Totalexhibitions = _context.Exhibitions.Count();
            return View();
        }

        public IActionResult Exhibitionss()
        {
            ViewBag.Competitions = _context.Competitions.ToList();

            ViewBag.TotalCompetitions = _context.Competitions.Count();

            // PREVIOUS AWARDS
            ViewBag.Awardees = _context.Awards
                .Include(x => x.Student)
                .Include(x => x.Competition)
                .OrderByDescending(x => x.AwardDate)
                .Take(10)
                .ToList();

            // TOTAL SUBMISSIONS FOR ONGOING
            ViewBag.TotalSubmissions = _context.Submissions
                .Count();

            ViewBag.exhibitions = _context.Exhibitions.ToList();
            ViewBag.Totalexhibitions = _context.Exhibitions.Count();
            return View();
        }
    }
}