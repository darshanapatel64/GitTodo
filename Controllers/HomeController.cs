using Microsoft.AspNetCore.Mvc;

namespace GitTodo.Controllers
{
    public class HomeController : Controller
    {
        // GET: TodoController
        public ActionResult Index()
        {
            return View();
        }

    }
}




