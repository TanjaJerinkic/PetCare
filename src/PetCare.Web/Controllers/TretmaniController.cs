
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
    public class TretmaniController : Controller
    {
        private readonly ITretmanService _tretmanService;
        private readonly PetCareDbContext _context;

        public TretmaniController(
            ITretmanService tretmanService,
            PetCareDbContext context)
        {
            _tretmanService = tretmanService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tretmani = await _tretmanService.GetAllAsync();
            return View(tretmani);
        }

        public async Task<IActionResult> Create()
        {
            await UcitajTermine();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tretman tretman)
        {
            if (!ModelState.IsValid)
            {
                await UcitajTermine(tretman);
                return View(tretman);
            }

            await _tretmanService.AddAsync(tretman);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var tretman = await _tretmanService.GetByIdAsync(id);

            if (tretman == null)
                return NotFound();

            await UcitajTermine(tretman);
            return View(tretman);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tretman tretman)
        {
            if (id != tretman.TretmanId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await UcitajTermine(tretman);
                return View(tretman);
            }

            await _tretmanService.UpdateAsync(tretman);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var tretman = await _tretmanService.GetByIdAsync(id);

            if (tretman == null)
                return NotFound();

            return View(tretman);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _tretmanService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task UcitajTermine(Tretman? tretman = null)
        {
            var termini = await _context.Termini
                .Include(t => t.Ljubimac)
                .Include(t => t.Usluga)
                .OrderByDescending(t => t.DatumVreme)
                .ToListAsync();

            var stavke = termini.Select(t => new
            {
                t.TerminId,
                Opis = t.DatumVreme.ToString("dd.MM.yyyy HH:mm")
                    + " - " + t.Ljubimac.Ime
                    + " - " + t.Usluga.Naziv
            }).ToList();

            ViewBag.Termini = new SelectList(
                stavke,
                "TerminId",
                "Opis",
                tretman?.TerminId);
        }
    }
}
