
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Entities;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class ZaposleniController : Controller
    {
        private readonly IZaposleniService _zaposleniService;

        public ZaposleniController(IZaposleniService zaposleniService)
        {
            _zaposleniService = zaposleniService;
        }

        public async Task<IActionResult> Index()
        {
            var zaposleni = await _zaposleniService.GetAllAsync();
            return View(zaposleni);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Zaposleni zaposleni)
        {
            if (!ModelState.IsValid)
                return View(zaposleni);

            await _zaposleniService.AddAsync(zaposleni);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            return View(zaposleni);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Zaposleni zaposleni)
        {
            if (id != zaposleni.ZaposleniId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(zaposleni);

            await _zaposleniService.UpdateAsync(zaposleni);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            return View(zaposleni);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _zaposleniService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
