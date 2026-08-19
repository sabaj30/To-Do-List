using Microsoft.AspNetCore.Mvc;

namespace ToDoListTask.Api.Contrllers
{
    public class TaskController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
