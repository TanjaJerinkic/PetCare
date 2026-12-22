
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
            return View(zaposleni);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Zaposleni zaposleni)
        {
            if (!ModelState.IsValid)
                return View(zaposleni);

            await _zaposleniService.AddAsync(zaposleni);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            return View(zaposleni);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Zaposleni zaposleni)
        {
            if (id != zaposleni.ZaposleniId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(zaposleni);

            await _zaposleniService.UpdateAsync(zaposleni);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var zaposleni = await _zaposleniService.GetByIdAsync(id);

            if (zaposleni == null)
                return NotFound();

            return View(zaposleni);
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
