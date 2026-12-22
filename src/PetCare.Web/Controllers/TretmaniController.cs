using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class TretmaniController : Controller
    {
        private readonly ITretmanService _tretmanService;
        private readonly ITerminService _terminService;

        public TretmaniController(
            ITretmanService tretmanService,
            ITerminService terminService)
        {
            _tretmanService = tretmanService;
            _terminService = terminService;
        }

        public async Task<IActionResult> Index()
        {
            var tretmani = await _tretmanService.GetAllAsync();

            var model = tretmani.Select(t => new TretmanViewModel
            {
                TretmanId = t.TretmanId,
                Opis = t.Opis,
                Napomena = t.Napomena,
                DatumTretmana = t.DatumTretmana,
                TerminId = t.TerminId,
                ImeLjubimca = t.ImeLjubimca,
                NazivUsluge = t.NazivUsluge
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            await UcitajTermine();

            return View(new TretmanViewModel
            {
                DatumTretmana = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TretmanViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await UcitajTermine(model);
                return View(model);
            }

            var tretman = new TretmanDto
            {
                Opis = model.Opis,
                Napomena = model.Napomena,
                DatumTretmana = model.DatumTretmana,
                TerminId = model.TerminId
            };

            await _tretmanService.AddAsync(tretman);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tretman = await _tretmanService.GetByIdAsync(id);

            if (tretman == null)
                return NotFound();

            var model = new TretmanViewModel
            {
                TretmanId = tretman.TretmanId,
                Opis = tretman.Opis,
                Napomena = tretman.Napomena,
                DatumTretmana = tretman.DatumTretmana,
                TerminId = tretman.TerminId,
                ImeLjubimca = tretman.ImeLjubimca,
                NazivUsluge = tretman.NazivUsluge
            };

            await UcitajTermine(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TretmanViewModel model)
        {
            if (id != model.TretmanId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await UcitajTermine(model);
                return View(model);
            }

            var tretman = new TretmanDto
            {
                TretmanId = model.TretmanId,
                Opis = model.Opis,
                Napomena = model.Napomena,
                DatumTretmana = model.DatumTretmana,
                TerminId = model.TerminId
            };

            await _tretmanService.UpdateAsync(tretman);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var tretman = await _tretmanService.GetByIdAsync(id);

            if (tretman == null)
                return NotFound();

            var model = new TretmanViewModel
            {
                TretmanId = tretman.TretmanId,
                Opis = tretman.Opis,
                Napomena = tretman.Napomena,
                DatumTretmana = tretman.DatumTretmana,
                TerminId = tretman.TerminId,
                ImeLjubimca = tretman.ImeLjubimca,
                NazivUsluge = tretman.NazivUsluge
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _tretmanService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }

        private async Task UcitajTermine(TretmanViewModel? tretman = null)
        {
            var termini = await _terminService.GetAllAsync();

            var stavke = termini.Select(t => new
            {
                t.TerminId,
                Opis = t.DatumVreme.ToString("dd.MM.yyyy HH:mm")
                    + " - " + t.ImeLjubimca
                    + " - " + t.NazivUsluge
            }).ToList();

            ViewBag.Termini = new SelectList(
                stavke,
                "TerminId",
                "Opis",
                tretman?.TerminId);
        }
    }
}