
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;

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

            var model = usluge.Select(u => new UslugaViewModel
            {
                UslugaId = u.UslugaId,
                Naziv = u.Naziv,
                Opis = u.Opis,
                Cena = u.Cena,
                TrajanjeUMinutima = u.TrajanjeUMinutima,
                Aktivna = u.Aktivna
            }).ToList();

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new UslugaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UslugaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var dto = new UslugaDto
            {
                Naziv = model.Naziv,
                Opis = model.Opis,
                Cena = model.Cena,
                TrajanjeUMinutima = model.TrajanjeUMinutima,
                Aktivna = model.Aktivna
            };

            await _uslugaService.AddAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var usluga = await _uslugaService.GetByIdAsync(id);

            if (usluga == null)
                return NotFound();

            var model = new UslugaViewModel
            {
                UslugaId = usluga.UslugaId,
                Naziv = usluga.Naziv,
                Opis = usluga.Opis,
                Cena = usluga.Cena,
                TrajanjeUMinutima = usluga.TrajanjeUMinutima,
                Aktivna = usluga.Aktivna
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UslugaViewModel model)
        {
            if (id != model.UslugaId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var dto = new UslugaDto
            {
                UslugaId = model.UslugaId,
                Naziv = model.Naziv,
                Opis = model.Opis,
                Cena = model.Cena,
                TrajanjeUMinutima = model.TrajanjeUMinutima,
                Aktivna = model.Aktivna
            };

            await _uslugaService.UpdateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var usluga = await _uslugaService.GetByIdAsync(id);

            if (usluga == null)
                return NotFound();

            var model = new UslugaViewModel
            {
                UslugaId = usluga.UslugaId,
                Naziv = usluga.Naziv,
                Opis = usluga.Opis,
                Cena = usluga.Cena,
                TrajanjeUMinutima = usluga.TrajanjeUMinutima,
                Aktivna = usluga.Aktivna
            };

            return View(model);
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
