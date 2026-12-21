
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class TerminiController : Controller
    {
        private readonly ITerminService _terminService;
        private readonly PetCareDbContext _context;

        public TerminiController(
            ITerminService terminService,
            PetCareDbContext context)
        {
            _terminService = terminService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var termini = await _terminService.GetAllAsync();
            return View(termini);
        }

        public async Task<IActionResult> Create()
        {
            await UcitajPodatke();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Termin termin)
        {
            if (!ModelState.IsValid)
            {
                await UcitajPodatke(termin);
                return View(termin);
            }

            await _terminService.AddAsync(termin);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var termin = await _terminService.GetByIdAsync(id);

            if (termin == null)
                return NotFound();

            await UcitajPodatke(termin);
            return View(termin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Termin termin)
        {
            if (id != termin.TerminId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await UcitajPodatke(termin);
                return View(termin);
            }

            await _terminService.UpdateAsync(termin);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var termin = await _terminService.GetByIdAsync(id);

            if (termin == null)
                return NotFound();

            return View(termin);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _terminService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task UcitajPodatke(Termin? termin = null)
        {
            var ljubimci = await _context.Ljubimci
                .OrderBy(l => l.Ime)
                .ToListAsync();

            var usluge = await _context.Usluge
                .Where(u => u.Aktivna)
                .OrderBy(u => u.Naziv)
                .ToListAsync();

            var zaposleni = await _context.Zaposleni
                .Where(z => z.Aktivan)
                .OrderBy(z => z.Prezime)
                .ThenBy(z => z.Ime)
                .ToListAsync();

            ViewBag.Ljubimci = new SelectList(
                ljubimci, "LjubimacId", "Ime", termin?.LjubimacId);

            ViewBag.Usluge = new SelectList(
                usluge, "UslugaId", "Naziv", termin?.UslugaId);

            ViewBag.Zaposleni = new SelectList(
                zaposleni, "ZaposleniId", "Prezime", termin?.ZaposleniId);
        }
    }
}
