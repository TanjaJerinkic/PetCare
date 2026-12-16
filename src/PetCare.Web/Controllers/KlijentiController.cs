using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Entities;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class KlijentiController : Controller
    {
        private readonly IKlijentService _klijentService;

        public KlijentiController(IKlijentService klijentService)
        {
            _klijentService = klijentService;
        }

        public async Task<IActionResult> Index()
        {
            var klijenti = await _klijentService.GetAllAsync();
            return View(klijenti);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Klijent klijent)
        {
            if (!ModelState.IsValid)
                return View(klijent);

            await _klijentService.AddAsync(klijent);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var klijent = await _klijentService.GetByIdAsync(id);

            if (klijent == null)
                return NotFound();

            return View(klijent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Klijent klijent)
        {
            if (id != klijent.KlijentId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(klijent);

            await _klijentService.UpdateAsync(klijent);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var klijent = await _klijentService.GetByIdAsync(id);

            if (klijent == null)
                return NotFound();

            return View(klijent);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _klijentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}