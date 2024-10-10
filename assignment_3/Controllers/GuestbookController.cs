using Microsoft.AspNetCore.Mvc;

namespace assignment_3.Controllers;

public class GuestbookController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}