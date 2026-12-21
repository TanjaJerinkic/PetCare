using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class PlacanjaController : Controller
    {
        private readonly IPlacanjeService _placanjeService;
        private readonly PetCareDbContext _context;

        public PlacanjaController(
            IPlacanjeService placanjeService,
            PetCareDbContext context)
        {
            _placanjeService = placanjeService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var placanja = await _placanjeService.GetAllAsync();
            return View(placanja);
        }

        public async Task<IActionResult> Create()
        {
            await PopuniTermine();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Placanje placanje)
        {
            if (ModelState.IsValid)
            {
                await _placanjeService.AddAsync(placanje);
                return RedirectToAction(nameof(Index));
            }

            await PopuniTermine(placanje.TerminId);
            return View(placanje);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var placanje = await _placanjeService.GetByIdAsync(id);

            if (placanje == null)
                return NotFound();

            await PopuniTermine(placanje.TerminId);
            return View(placanje);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Placanje placanje)
        {
            if (id != placanje.PlacanjeId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _placanjeService.UpdateAsync(placanje);
                return RedirectToAction(nameof(Index));
            }

            await PopuniTermine(placanje.TerminId);
            return View(placanje);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var placanje = await _placanjeService.GetByIdAsync(id);

            if (placanje == null)
                return NotFound();

            return View(placanje);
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
            var termini = await _context.Termini
                .Include(t => t.Ljubimac)
                .Include(t => t.Usluga)
                .ToListAsync();

            ViewBag.TerminId = new SelectList(
                termini.Select(t => new
                {
                    t.TerminId,
                    Prikaz = $"{t.Ljubimac!.Ime} - {t.Usluga!.Naziv} ({t.DatumVreme:dd.MM.yyyy. HH:mm})"
                }),
                "TerminId",
                "Prikaz",
                selectedId);
        }
    }
}