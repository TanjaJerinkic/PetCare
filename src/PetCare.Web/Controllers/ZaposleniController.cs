using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PetCare.BLL.DTOs;
using PetCare.BLL.Interfaces;
using PetCare.DAL.Entities;
using PetCare.Web.ViewModels;

namespace PetCare.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class ZaposleniController : Controller
    {
        private readonly IZaposleniService _zaposleniService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ZaposleniController(
            IZaposleniService zaposleniService,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _zaposleniService = zaposleniService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var zaposleni = await _zaposleniService.GetAllAsync();

            var model = zaposleni.Select(z => new ZaposleniViewModel
            {
                ZaposleniId = z.ZaposleniId,
                Ime = z.Ime,
                Prezime = z.Prezime,
                Email = z.Email,
                Telefon = z.Telefon,
                Specijalnost = z.Specijalnost,
                Aktivan = z.Aktivan,
                ApplicationUserId = z.ApplicationUserId
            }).ToList();

            return View(model);
        }

        public IActionResult Create()
        {
            return View(new ZaposleniViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ZaposleniViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var zaposleni = new ZaposleniDto
            {
                Ime = model.Ime,
                Prezime = model.Prezime,
                Email = model.Email,
                Telefon = model.Telefon,
                Specijalnost = model.Specijalnost,
                Aktivan = model.Aktivan
            };

            await _zaposleniService.AddAsync(zaposleni);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            var model = new ZaposleniViewModel
            {
                ZaposleniId = zaposleni.ZaposleniId,
                Ime = zaposleni.Ime,
                Prezime = zaposleni.Prezime,
                Email = zaposleni.Email,
                Telefon = zaposleni.Telefon,
                Specijalnost = zaposleni.Specijalnost,
                Aktivan = zaposleni.Aktivan,
                ApplicationUserId = zaposleni.ApplicationUserId
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ZaposleniViewModel model)
        {
            if (id != model.ZaposleniId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var postojeciZaposleni = await _zaposleniService.GetByIdAsync(id);

            if (postojeciZaposleni == null)
                return NotFound();

            postojeciZaposleni.Ime = model.Ime;
            postojeciZaposleni.Prezime = model.Prezime;
            postojeciZaposleni.Email = model.Email;
            postojeciZaposleni.Telefon = model.Telefon;
            postojeciZaposleni.Specijalnost = model.Specijalnost;
            postojeciZaposleni.Aktivan = model.Aktivan;

            await _zaposleniService.UpdateAsync(postojeciZaposleni);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            var model = new ZaposleniViewModel
            {
                ZaposleniId = zaposleni.ZaposleniId,
                Ime = zaposleni.Ime,
                Prezime = zaposleni.Prezime,
                Email = zaposleni.Email,
                Telefon = zaposleni.Telefon,
                Specijalnost = zaposleni.Specijalnost,
                Aktivan = zaposleni.Aktivan,
                ApplicationUserId = zaposleni.ApplicationUserId
            };

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _zaposleniService.DeleteAsync(id);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> KreirajNalog(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            if (!string.IsNullOrEmpty(zaposleni.ApplicationUserId))
            {
                TempData["Greska"] = "Ovaj zaposleni već ima korisnički nalog.";
                return RedirectToAction(nameof(Index));
            }

            return View(new KreiranjeNalogaZaposlenogViewModel
            {
                ZaposleniId = zaposleni.ZaposleniId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KreirajNalog(
            KreiranjeNalogaZaposlenogViewModel model)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(model.ZaposleniId);

            if (zaposleni == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            if (!string.IsNullOrEmpty(zaposleni.ApplicationUserId))
            {
                ModelState.AddModelError("", "Zaposleni već ima korisnički nalog.");
                return View(model);
            }

            var email = zaposleni.Email.Trim();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Ime = zaposleni.Ime,
                Prezime = zaposleni.Prezime,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Lozinka);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            const string roleName = "Zaposleni";

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await _roleManager.CreateAsync(
                    new IdentityRole(roleName));

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);

            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in addRoleResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            zaposleni.ApplicationUserId = user.Id;
            await _zaposleniService.UpdateAsync(zaposleni);

            TempData["Poruka"] = "Korisnički nalog zaposlenog je uspešno kreiran.";

            return RedirectToAction(nameof(Index));
        }
    }
}