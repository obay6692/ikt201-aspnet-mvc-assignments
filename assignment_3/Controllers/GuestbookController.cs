using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using assignment_3.Data;
using assignment_3.Models;
 // fjfjfjfjidjdfijdfij
namespace assignment_3.Controllers
{
    public class GuestbookController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GuestbookController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Gdododpospopl
        public async Task<IActionResult> Index()
        {
            
            var entries = await _context.GuestbookEntries.ToListAsync();
            return View(entries);
            
        }

        // apapapssodldl
        public IActionResult Add()
        {
            return View(new GuestbookEntry());
        }

        // post methooodd
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(GuestbookEntry entry)
        {
            if (ModelState.IsValid)
                //wtwtwgsgs
            {
                _context.Add(entry);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            //jjjj
            return View(entry);
        }
    }
}