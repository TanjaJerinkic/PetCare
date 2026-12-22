using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class LjubimciController : Controller
    {
        private readonly ILjubimacService _ljubimacService;
        private readonly IKlijentService _klijentService;

        public LjubimciController(
            ILjubimacService ljubimacService,
            IKlijentService klijentService)
        {
            _ljubimacService = ljubimacService;
            _klijentService = klijentService;
        }

        public async Task<IActionResult> Index()
        {
            var ljubimci = await _ljubimacService.GetAllAsync();

            var model = ljubimci.Select(l => new LjubimacViewModel
            {
                LjubimacId = l.LjubimacId,
                Ime = l.Ime,
                Vrsta = l.Vrsta,
                Rasa = l.Rasa,
                Starost = l.Starost,
                Pol = l.Pol,
                Napomena = l.Napomena,
                KlijentId = l.KlijentId,
                ImeKlijenta = l.ImeKlijenta
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            await UcitajKlijente();
            return View(new LjubimacViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LjubimacViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await UcitajKlijente(model.KlijentId);
                return View(model);
            }

            var dto = new LjubimacDto
            {
                Ime = model.Ime,
                Vrsta = model.Vrsta,
                Rasa = model.Rasa,
                Starost = model.Starost,
                Pol = model.Pol,
                Napomena = model.Napomena,
                KlijentId = model.KlijentId
            };

            await _ljubimacService.AddAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ljubimac = await _ljubimacService.GetByIdAsync(id);

            if (ljubimac == null)
                return NotFound();

            var model = new LjubimacViewModel
            {
                LjubimacId = ljubimac.LjubimacId,
                Ime = ljubimac.Ime,
                Vrsta = ljubimac.Vrsta,
                Rasa = ljubimac.Rasa,
                Starost = ljubimac.Starost,
                Pol = ljubimac.Pol,
                Napomena = ljubimac.Napomena,
                KlijentId = ljubimac.KlijentId,
                ImeKlijenta = ljubimac.ImeKlijenta
            };

            await UcitajKlijente(model.KlijentId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LjubimacViewModel model)
        {
            if (id != model.LjubimacId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await UcitajKlijente(model.KlijentId);
                return View(model);
            }

            var dto = new LjubimacDto
            {
                LjubimacId = model.LjubimacId,
                Ime = model.Ime,
                Vrsta = model.Vrsta,
                Rasa = model.Rasa,
                Starost = model.Starost,
                Pol = model.Pol,
                Napomena = model.Napomena,
                KlijentId = model.KlijentId
            };

            await _ljubimacService.UpdateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ljubimac = await _ljubimacService.GetByIdAsync(id);

            if (ljubimac == null)
                return NotFound();

            var model = new LjubimacViewModel
            {
                LjubimacId = ljubimac.LjubimacId,
                Ime = ljubimac.Ime,
                Vrsta = ljubimac.Vrsta,
                Rasa = ljubimac.Rasa,
                Starost = ljubimac.Starost,
                Pol = ljubimac.Pol,
                Napomena = ljubimac.Napomena,
                KlijentId = ljubimac.KlijentId,
                ImeKlijenta = ljubimac.ImeKlijenta
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ljubimacService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }

        private async Task UcitajKlijente(int? izabraniKlijentId = null)
        {
            var klijenti = await _klijentService.GetAllAsync();

            var lista = klijenti
                .OrderBy(k => k.Prezime)
                .ThenBy(k => k.Ime)
                .Select(k => new
                {
                    k.KlijentId,
                    PunoIme = k.Ime + " " + k.Prezime
                })
                .ToList();

            ViewBag.Klijenti = new SelectList(
                lista,
                "KlijentId",
                "PunoIme",
                izabraniKlijentId);
        }
    }
}