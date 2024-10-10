using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; // Legg til denne for UserManager
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using assignment_4.Data;
using assignment_4.Models;

[Authorize]
public class BlogController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager; // Legger til UserManager

    // Konstruktør med injeksjon av UserManager
    public BlogController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager; // Sett UserManager
    }

    // GET: Blog/Index
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {

        var blogPosts = await _context.BlogPosts
            .Include(b => b.User) // Correct, include the navigation property
            .ToListAsync();

        return View(blogPosts);
    }


    // GET: Blog/Add
    [Authorize]
    public IActionResult Add()
    {
        return View();
    }

// POST: Blog/Add
    [HttpPost]
    public async Task<IActionResult> Add(BlogPost blogPost)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            // Logg ut eller returner en melding
            return Unauthorized();
        }

        blogPost.UserId = user.Id;
        blogPost.Nickname = user.Nickname;
        blogPost.CreatedAt = DateTime.Now;

        _context.BlogPosts.Add(blogPost);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }


    // GET: Blog/Edit/5
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var blogPost = await _context.BlogPosts.FindAsync(id);

        if (blogPost == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);

        if (blogPost.UserId != user.Id)
        {
            return Forbid();
        }

        return View(blogPost);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
// POST: /Blog/Edit/1
    public async Task<IActionResult> Edit(BlogPost blogPost)
    {
        var originalPost = await _context.BlogPosts.FindAsync(blogPost.Id);
        if (originalPost == null || originalPost.UserId != _userManager.GetUserId(User))
        {
            return RedirectToAction("Index"); // Redirect if the post is not found or the user doesn't own the post
        }

        // Update the original post with the new values
        originalPost.Title = blogPost.Title;
        originalPost.Summary = blogPost.Summary;
        originalPost.Content = blogPost.Content;
        originalPost.CreatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
