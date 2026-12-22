
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PlacanjaController : Controller
    {
        private readonly IPlacanjeService _placanjeService;
        private readonly ITerminService _terminService;

        public PlacanjaController(
            IPlacanjeService placanjeService,
            ITerminService terminService)
        {
            _placanjeService = placanjeService;
            _terminService = terminService;
        }

        public async Task<IActionResult> Index()
        {
            var placanja = await _placanjeService.GetAllAsync();

            var model = placanja.Select(p => new PlacanjeViewModel
            {
                PlacanjeId = p.PlacanjeId,
                Iznos = p.Iznos,
                DatumPlacanja = p.DatumPlacanja,
                NacinPlacanja = p.NacinPlacanja,
                Status = p.Status,
                TerminId = p.TerminId,
                ImeLjubimca = p.ImeLjubimca,
                NazivUsluge = p.NazivUsluge
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            await PopuniTermine();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlacanjeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = new PlacanjeDto
                {
                    Iznos = model.Iznos,
                    DatumPlacanja = model.DatumPlacanja,
                    NacinPlacanja = model.NacinPlacanja,
                    Status = model.Status,
                    TerminId = model.TerminId
                };

                await _placanjeService.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }

            await PopuniTermine(model.TerminId);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var placanje = await _placanjeService.GetByIdAsync(id);

            if (placanje == null)
                return NotFound();

            var model = new PlacanjeViewModel
            {
                PlacanjeId = placanje.PlacanjeId,
                Iznos = placanje.Iznos,
                DatumPlacanja = placanje.DatumPlacanja,
                NacinPlacanja = placanje.NacinPlacanja,
                Status = placanje.Status,
                TerminId = placanje.TerminId,
                ImeLjubimca = placanje.ImeLjubimca,
                NazivUsluge = placanje.NazivUsluge
            };

            await PopuniTermine(model.TerminId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlacanjeViewModel model)
        {
            if (id != model.PlacanjeId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var dto = new PlacanjeDto
                {
                    PlacanjeId = model.PlacanjeId,
                    Iznos = model.Iznos,
                    DatumPlacanja = model.DatumPlacanja,
                    NacinPlacanja = model.NacinPlacanja,
                    Status = model.Status,
                    TerminId = model.TerminId
                };

                await _placanjeService.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }

            await PopuniTermine(model.TerminId);
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var placanje = await _placanjeService.GetByIdAsync(id);

            if (placanje == null)
                return NotFound();

            var model = new PlacanjeViewModel
            {
                PlacanjeId = placanje.PlacanjeId,
                Iznos = placanje.Iznos,
                DatumPlacanja = placanje.DatumPlacanja,
                NacinPlacanja = placanje.NacinPlacanja,
                Status = placanje.Status,
                TerminId = placanje.TerminId,
                ImeLjubimca = placanje.ImeLjubimca,
                NazivUsluge = placanje.NazivUsluge
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _placanjeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task PopuniTermine(int? selectedId = null)
        {
            var termini = await _terminService.GetAllAsync();

            ViewBag.TerminId = new SelectList(
                termini.Select(t => new
                {
                    t.TerminId,
                    Prikaz = $"{t.ImeLjubimca} - {t.NazivUsluge} ({t.DatumVreme:dd.MM.yyyy. HH:mm})"
                }),
                "TerminId",
                "Prikaz",
                selectedId);
        }
    }
}
