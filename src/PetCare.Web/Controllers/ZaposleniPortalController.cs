
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;
using System.Security.Claims;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Zaposleni")]
    public class ZaposleniPortalController : Controller
    {
        private readonly IZaposleniService _zaposleniService;
        private readonly ITerminService _terminService;

        public ZaposleniPortalController(
            IZaposleniService zaposleniService,
            ITerminService terminService)
        {
            _zaposleniService = zaposleniService;
            _terminService = terminService;
        }

        public async Task<IActionResult> MojiTermini()
        {
            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var zaposleni = await _zaposleniService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (zaposleni == null)
                return NotFound("Podaci o zaposlenom nisu pronađeni.");

            var termini = await _terminService
                .GetByZaposleniIdAsync(zaposleni.ZaposleniId);

            var model = termini.Select(t => new TerminViewModel
            {
                TerminId = t.TerminId,
                DatumVreme = t.DatumVreme,
                Status = t.Status,
                Napomena = t.Napomena,
                LjubimacId = t.LjubimacId,
                ImeLjubimca = t.ImeLjubimca,
                UslugaId = t.UslugaId,
                NazivUsluge = t.NazivUsluge,
                ZaposleniId = t.ZaposleniId
            }).ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PromeniStatus(int id, string status)
        {
            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var zaposleni = await _zaposleniService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (zaposleni == null)
                return NotFound();

            var termin = await _terminService.GetByIdAsync(id);

            if (termin == null ||
                termin.ZaposleniId != zaposleni.ZaposleniId)
                return NotFound();

            var dozvoljeniStatusi = new[]
            {
                "Zakazan",
                "U toku",
                "Završen"
            };

            if (!dozvoljeniStatusi.Contains(status))
                return BadRequest("Neispravan status.");

            termin.Status = status;

            await _terminService.UpdateAsync(termin);

            return RedirectToAction(nameof(MojiTermini));
        }
    }
}
