using crud_task.data;
using crud_task.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;


namespace crud_task.Controllers
{
    public class HomeController : Controller
    {


        private readonly ApplicationDbContext DbContext;



        public HomeController(ApplicationDbContext dbContext)
        {
            this.DbContext = dbContext;
        }



        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }


        public IActionResult Login()
        {
            return View();
        }


        public async Task<IActionResult> Dashboard()    
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var student = await DbContext.Students.FindAsync(Guid.Parse(userId));

            ViewBag.Id = student.id;
            ViewBag.FullName = student.FullName;
            ViewBag.Email = student.Email;
            ViewBag.Phone = student.Phone;
            ViewBag.Gender = student.Gender;
            ViewBag.Course = student.Course;
            ViewBag.DOB = student.DOB.ToShortDateString();
            ViewBag.Address = student.Address;

            return View();
        }



      



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
