using Microsoft.AspNetCore.Mvc;

namespace crud_task.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {

           
            return View();


        }



        public IActionResult Dashboard()
        {

            
            return View();
        
    }
   
    
    
    }
}
