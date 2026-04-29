using Microsoft.AspNetCore.Mvc;
using WebApplication2.DAL.Contexts;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context
        (AppDbContext context)
        {
            _context = context;
        }
    }
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
