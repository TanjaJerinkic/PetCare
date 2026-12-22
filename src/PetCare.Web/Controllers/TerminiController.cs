using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class TerminiController : Controller
    {
        private readonly ITerminService _terminService;
        private readonly ILjubimacService _ljubimacService;
        private readonly IUslugaService _uslugaService;
        private readonly IZaposleniService _zaposleniService;

        public TerminiController(
            ITerminService terminService,
            ILjubimacService ljubimacService,
            IUslugaService uslugaService,
            IZaposleniService zaposleniService)
        {
            _terminService = terminService;
            _ljubimacService = ljubimacService;
            _uslugaService = uslugaService;
            _zaposleniService = zaposleniService;
        }

        public async Task<IActionResult> Index()
        {
            var termini = await _terminService.GetAllAsync();

            var model = termini.Select(t => new TerminViewModel
            {
                TerminId = t.TerminId,
                DatumVreme = t.DatumVreme,
                Status = t.Status,
                Napomena = t.Napomena,
                LjubimacId = t.LjubimacId,
                ImeLjubimca = t.ImeLjubimca,
                ImeVlasnika = t.ImeVlasnika,
                PrezimeVlasnika = t.PrezimeVlasnika,
                UslugaId = t.UslugaId,
                NazivUsluge = t.NazivUsluge,
                ZaposleniId = t.ZaposleniId,
                ImeZaposlenog = t.ImeZaposlenog,
                PrezimeZaposlenog = t.PrezimeZaposlenog
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            await UcitajPodatke();

            return View(new TerminViewModel
            {
                DatumVreme = DateTime.Now.AddDays(1),
                Status = "Zakazan"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TerminViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await UcitajPodatke(model);
                return View(model);
            }

            var termin = new TerminDto
            {
                DatumVreme = model.DatumVreme,
                Status = model.Status,
                Napomena = model.Napomena,
                LjubimacId = model.LjubimacId,
                UslugaId = model.UslugaId,
                ZaposleniId = model.ZaposleniId
            };

            await _terminService.AddAsync(termin);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var termin = await _terminService.GetByIdAsync(id);

            if (termin == null)
                return NotFound();

            var model = new TerminViewModel
            {
                TerminId = termin.TerminId,
                DatumVreme = termin.DatumVreme,
                Status = termin.Status,
                Napomena = termin.Napomena,
                LjubimacId = termin.LjubimacId,
                UslugaId = termin.UslugaId,
                ZaposleniId = termin.ZaposleniId
            };

            await UcitajPodatke(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TerminViewModel model)
        {
            if (id != model.TerminId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await UcitajPodatke(model);
                return View(model);
            }

            var termin = new TerminDto
            {
                TerminId = model.TerminId,
                DatumVreme = model.DatumVreme,
                Status = model.Status,
                Napomena = model.Napomena,
                LjubimacId = model.LjubimacId,
                UslugaId = model.UslugaId,
                ZaposleniId = model.ZaposleniId
            };

            await _terminService.UpdateAsync(termin);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var termin = await _terminService.GetByIdAsync(id);

            if (termin == null)
                return NotFound();

            var model = new TerminViewModel
            {
                TerminId = termin.TerminId,
                DatumVreme = termin.DatumVreme,
                Status = termin.Status,
                Napomena = termin.Napomena,
                ImeLjubimca = termin.ImeLjubimca,
                NazivUsluge = termin.NazivUsluge,
                ImeZaposlenog = termin.ImeZaposlenog,
                PrezimeZaposlenog = termin.PrezimeZaposlenog
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _terminService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }

        private async Task UcitajPodatke(TerminViewModel? termin = null)
        {
            var ljubimci = await _ljubimacService.GetAllAsync();
            var usluge = await _uslugaService.GetAktivneAsync();
            var zaposleni = await _zaposleniService.GetAktivniAsync();

            ViewBag.Ljubimci = new SelectList(
                ljubimci, "LjubimacId", "Ime", termin?.LjubimacId);

            ViewBag.Usluge = new SelectList(
                usluge, "UslugaId", "Naziv", termin?.UslugaId);

            ViewBag.Zaposleni = new SelectList(
                zaposleni, "ZaposleniId", "Prezime", termin?.ZaposleniId);
        }
    }
}