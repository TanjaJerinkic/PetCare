
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Data;
using PetCare.DAL.Entities;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class LjubimciController : Controller
    {
        private readonly ILjubimacService _ljubimacService;
        private readonly PetCareDbContext _context;

        public LjubimciController(
            ILjubimacService ljubimacService,
            PetCareDbContext context)
        {
            _ljubimacService = ljubimacService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ljubimci = await _ljubimacService.GetAllAsync();
            return View(ljubimci);
        }

        public async Task<IActionResult> Create()
        {
            await UcitajKlijente();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ljubimac ljubimac)
        {
            if (!ModelState.IsValid)
            {
                await UcitajKlijente(ljubimac.KlijentId);
                return View(ljubimac);
            }

            await _ljubimacService.AddAsync(ljubimac);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ljubimac = await _ljubimacService.GetByIdAsync(id);

            if (ljubimac == null)
                return NotFound();

            await UcitajKlijente(ljubimac.KlijentId);
            return View(ljubimac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ljubimac ljubimac)
        {
            if (id != ljubimac.LjubimacId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await UcitajKlijente(ljubimac.KlijentId);
                return View(ljubimac);
            }

            await _ljubimacService.UpdateAsync(ljubimac);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ljubimac = await _ljubimacService.GetByIdAsync(id);

            if (ljubimac == null)
                return NotFound();

            return View(ljubimac);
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
            var klijenti = await _context.Klijenti
                .OrderBy(k => k.Prezime)
                .ThenBy(k => k.Ime)
                .Select(k => new
                {
                    k.KlijentId,
                    PunoIme = k.Ime + " " + k.Prezime
                })
                .ToListAsync();

            ViewBag.Klijenti = new SelectList(
                klijenti,
                "KlijentId",
                "PunoIme",
                izabraniKlijentId);
        }
    }
}
