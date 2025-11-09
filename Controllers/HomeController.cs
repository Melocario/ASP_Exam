using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Data;
using StudentAttendanceSystem.Models;

namespace StudentAttendanceSystem.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly FinalExam2025Context _context;

    public HomeController(ILogger<HomeController> logger, FinalExam2025Context context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Teachers = new List<Teacher>(); // Initialize empty list
        
        // If user is admin, load teachers list
        if (User.IsInRole("admin"))
        {
            try
            {
                var teachers = await _context.Teachers
                    .Include(t => t.User)
                    .Where(t => t.User.IsActive)
                    .ToListAsync();
                ViewBag.Teachers = teachers.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading teachers for home page");
                ViewBag.Teachers = new List<Teacher>();
            }
        }
        
        // Show home page for all authenticated users
        // They can navigate to dashboard using the navigation menu
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
