
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Entities;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class UslugeController : Controller
    {
        private readonly IUslugaService _uslugaService;

        public UslugeController(IUslugaService uslugaService)
        {
            _uslugaService = uslugaService;
        }

        public async Task<IActionResult> Index()
        {
            var usluge = await _uslugaService.GetAllAsync();
            return View(usluge);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usluga usluga)
        {
            if (!ModelState.IsValid)
                return View(usluga);

            await _uslugaService.AddAsync(usluga);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var usluga = await _uslugaService.GetByIdAsync(id);

            if (usluga == null)
                return NotFound();

            return View(usluga);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usluga usluga)
        {
            if (id != usluga.UslugaId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(usluga);

            await _uslugaService.UpdateAsync(usluga);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var usluga = await _uslugaService.GetByIdAsync(id);

            if (usluga == null)
                return NotFound();

            return View(usluga);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _uslugaService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
