
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.Web.ViewModels;
using System.Security.Claims;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Klijent")]
    public class KlijentPortalController : Controller
    {
        private readonly IKlijentService _klijentService;
        private readonly ILjubimacService _ljubimacService;
        private readonly IUslugaService _uslugaService;
        private readonly ITerminService _terminService;
        private readonly IZaposleniService _zaposleniService;

        public KlijentPortalController(
            IKlijentService klijentService,
            ILjubimacService ljubimacService,
            IUslugaService uslugaService,
            ITerminService terminService,
            IZaposleniService zaposleniService)
        {
            _klijentService = klijentService;
            _ljubimacService = ljubimacService;
            _uslugaService = uslugaService;
            _terminService = terminService;
            _zaposleniService = zaposleniService;
        }

        // Prikaz ljubimaca prijavljenog klijenta
        public async Task<IActionResult> MojiLjubimci()
        {
            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var klijent = await _klijentService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (klijent == null)
                return NotFound("Podaci o klijentu nisu pronađeni.");

            var ljubimci = await _ljubimacService
                .GetByKlijentIdAsync(klijent.KlijentId);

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

        // Prikaz forme za dodavanje ljubimca
        [HttpGet]
        public IActionResult DodajLjubimca()
        {
            return View();
        }

        // Čuvanje novog ljubimca
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajLjubimca(
            DodajLjubimcaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var klijent = await _klijentService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (klijent == null)
                return NotFound("Podaci o klijentu nisu pronađeni.");

            var ljubimac = new LjubimacDto
            {
                Ime = model.Ime.Trim(),
                Vrsta = model.Vrsta.Trim(),
                Rasa = model.Rasa.Trim(),
                Starost = model.Starost,
                Pol = model.Pol,
                Napomena = model.Napomena,
                KlijentId = klijent.KlijentId
            };

            await _ljubimacService.AddForKlijentAsync(
                ljubimac, klijent.KlijentId);

            return RedirectToAction(nameof(MojiLjubimci));
        }

        // Prikaz aktivnih usluga
        public async Task<IActionResult> Usluge()
        {
            var usluge = await _uslugaService.GetAktivneAsync();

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

        // Popunjavanje padajućih lista za zakazivanje
        private async Task PopuniListeAsync(int klijentId)
        {
            var ljubimci = await _ljubimacService
                .GetByKlijentIdAsync(klijentId);

            var usluge = await _uslugaService.GetAktivneAsync();

            var zaposleni = await _zaposleniService.GetAktivniAsync();

            ViewBag.Ljubimci = new SelectList(
                ljubimci, "LjubimacId", "Ime");

            ViewBag.Usluge = new SelectList(
                usluge, "UslugaId", "Naziv");

            ViewBag.Zaposleni = new SelectList(
                zaposleni, "ZaposleniId", "Prezime");
        }

        // Prikaz forme za zakazivanje termina
        [HttpGet]
        public async Task<IActionResult> ZakaziTermin()
        {
            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var klijent = await _klijentService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (klijent == null)
                return NotFound("Podaci o klijentu nisu pronađeni.");

            await PopuniListeAsync(klijent.KlijentId);

            return View(new ZakaziTerminViewModel
            {
                DatumVreme = DateTime.Today.AddDays(1).AddHours(12)
            });
        }

        // Čuvanje zakazanog termina
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZakaziTermin(
            ZakaziTerminViewModel model)
        {
            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var klijent = await _klijentService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (klijent == null)
                return NotFound("Podaci o klijentu nisu pronađeni.");

            if (model.DatumVreme <= DateTime.Now)
            {
                ModelState.AddModelError(
                    nameof(model.DatumVreme),
                    "Termin mora biti zakazan u budućnosti.");
            }

            var ljubimci = await _ljubimacService
                .GetByKlijentIdAsync(klijent.KlijentId);

            if (!ljubimci.Any(l => l.LjubimacId == model.LjubimacId))
            {
                ModelState.AddModelError(
                    nameof(model.LjubimacId),
                    "Izabrani ljubimac nije povezan sa vašim nalogom.");
            }

            var usluga = await _uslugaService.GetByIdAsync(model.UslugaId);

            if (usluga == null || !usluga.Aktivna)
            {
                ModelState.AddModelError(
                    nameof(model.UslugaId),
                    "Izabrana usluga nije dostupna.");
            }

            var zaposleni = await _zaposleniService
                .GetByIdAsync(model.ZaposleniId);

            if (zaposleni == null || !zaposleni.Aktivan)
            {
                ModelState.AddModelError(
                    nameof(model.ZaposleniId),
                    "Izabrani zaposleni nije dostupan.");
            }

            if (!ModelState.IsValid)
            {
                await PopuniListeAsync(klijent.KlijentId);
                return View(model);
            }

            var termin = new TerminDto
            {
                DatumVreme = model.DatumVreme,
                Status = "Zakazan",
                Napomena = model.Napomena,
                LjubimacId = model.LjubimacId,
                UslugaId = model.UslugaId,
                ZaposleniId = model.ZaposleniId
            };

            await _terminService.AddAsync(termin);

            return RedirectToAction(nameof(MojiTermini));
        }

        // Prikaz termina prijavljenog klijenta
        public async Task<IActionResult> MojiTermini()
        {
            var applicationUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(applicationUserId))
                return Unauthorized();

            var klijent = await _klijentService
                .GetByApplicationUserIdAsync(applicationUserId);

            if (klijent == null)
                return NotFound("Podaci o klijentu nisu pronađeni.");

            var termini = await _terminService
                .GetByKlijentIdAsync(klijent.KlijentId);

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
                ZaposleniId = t.ZaposleniId,
                ImeZaposlenog = t.ImeZaposlenog,
                PrezimeZaposlenog = t.PrezimeZaposlenog
            }).ToList();

            return View(model);
        }
    }
}
