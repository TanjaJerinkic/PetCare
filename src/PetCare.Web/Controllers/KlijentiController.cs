
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;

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

            var model = klijenti.Select(k => new KlijentViewModel
            {
                KlijentId = k.KlijentId,
                Ime = k.Ime,
                Prezime = k.Prezime,
                Email = k.Email,
                Telefon = k.Telefon,
                Adresa = k.Adresa
            }).ToList();

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new KlijentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KlijentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new KlijentDto
            {
                Ime = model.Ime,
                Prezime = model.Prezime,
                Email = model.Email,
                Telefon = model.Telefon,
                Adresa = model.Adresa
            };

            await _klijentService.AddAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var klijent = await _klijentService.GetByIdAsync(id);

            if (klijent == null)
                return NotFound();

            var model = new KlijentViewModel
            {
                KlijentId = klijent.KlijentId,
                Ime = klijent.Ime,
                Prezime = klijent.Prezime,
                Email = klijent.Email,
                Telefon = klijent.Telefon,
                Adresa = klijent.Adresa
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, KlijentViewModel model)
        {
            if (id != model.KlijentId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var dto = new KlijentDto
            {
                KlijentId = model.KlijentId,
                Ime = model.Ime,
                Prezime = model.Prezime,
                Email = model.Email,
                Telefon = model.Telefon,
                Adresa = model.Adresa
            };

            await _klijentService.UpdateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var klijent = await _klijentService.GetByIdAsync(id);

            if (klijent == null)
                return NotFound();

            var model = new KlijentViewModel
            {
                KlijentId = klijent.KlijentId,
                Ime = klijent.Ime,
                Prezime = klijent.Prezime,
                Email = klijent.Email,
                Telefon = klijent.Telefon,
                Adresa = klijent.Adresa
            };

            return View(model);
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
