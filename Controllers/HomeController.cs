using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication18.DAL;
using WebApplication18.Models;

namespace WebApplication18.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }


        public IActionResult Index()
        {
            List<Crypto> crypto = _db.Cryptos
                .Include(c => c.Category)
                .ToList();
            return View(crypto);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return View();
            }
            Crypto crypto = await _db.Cryptos
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);
            return View(crypto);
        }

    }
}
