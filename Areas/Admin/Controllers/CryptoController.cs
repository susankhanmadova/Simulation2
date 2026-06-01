using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication18.Areas.Admin.ViewModels.Cryptos;
using WebApplication18.DAL;
using WebApplication18.Migrations;
using WebApplication18.Models;
using WebApplication18.utilities;

namespace WebApplication18.Areas.Admin.Controllers
{
    [Authorize(Roles ="Admin")]
    [Area("Admin")]
    public class CryptoController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public CryptoController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;

        }
        public async Task<IActionResult> Index()
        {
            List<Crypto> cryptos = await _db.Cryptos
                .Include(c => c.Category)
                .ToListAsync();
            return View(cryptos);
        }
        public IActionResult Add()
        {
            ViewBag.Categories = _db.Categories.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(CreateCryptoVM cryptoVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (cryptoVM.ImageFile is null)
            {
                ModelState.AddModelError(string.Empty, "Image is null");
                return View();
            }
            if (!cryptoVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError(string.Empty, "Image is null");
                return View();
            }
            if (cryptoVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError(string.Empty, "Image is null");
                return View();
            }
            if (!ModelState.IsValid) { return View(cryptoVM); }
            Crypto crypto = new Crypto()
            {
                Name = cryptoVM.Name,
                Desc = cryptoVM.Desc,
                CategoryId = cryptoVM.CategoryId,
                
            };
            crypto.ImageUrl = cryptoVM.ImageFile.SaveImage(_env,"uploads/cryptos");
            await _db.Cryptos.AddAsync(crypto);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            Crypto crypto = await _db.Cryptos.FindAsync(id);
            crypto.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            Crypto crypto = await _db.Cryptos.FindAsync(id);
            crypto.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            Crypto crypto = await _db.Cryptos.FindAsync(id);
            UpdateCryptoVM cryptoVM = new UpdateCryptoVM()
            {
                Id = crypto.Id,
                  Name = crypto.Name,
                  Desc = crypto.Desc,
                  CategoryId = crypto.CategoryId,
                  ImageUrl = crypto.ImageUrl,
            };
            return View(cryptoVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateCryptoVM cryptoVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (cryptoVM.ImageFile is null)
            {
                ModelState.AddModelError(string.Empty, "Image is null");
                return View();
            }
            if (!cryptoVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError(string.Empty, "Image is null");
                return View();
            }
            if (cryptoVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError(string.Empty, "Image is null");
                return View();
            }
            if (!ModelState.IsValid) { return View(); }
            Crypto oldcrypto = await _db.Cryptos.FindAsync(cryptoVM.Id);
            oldcrypto.Name = cryptoVM.Name;
            oldcrypto.Desc = cryptoVM.Desc;
            oldcrypto.CategoryId = cryptoVM.CategoryId;
            oldcrypto.ImageUrl = cryptoVM.ImageFile.SaveImage(_env, "uploads/cryptos");
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
