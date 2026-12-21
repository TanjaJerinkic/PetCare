
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCare.DAL.Entities;
using PetCare.DAL.Data;

namespace PetCare.Web.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly PetCareDbContext _context;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            PetCareDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Unesite ime.")]
            [Display(Name = "Ime")]
            public string Ime { get; set; } = string.Empty;

            [Required(ErrorMessage = "Unesite prezime.")]
            [Display(Name = "Prezime")]
            public string Prezime { get; set; } = string.Empty;

            [Required(ErrorMessage = "Unesite email.")]
            [EmailAddress(ErrorMessage = "Unesite ispravnu email adresu.")]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Unesite lozinku.")]
            [StringLength(100, MinimumLength = 6,
                ErrorMessage = "Lozinka mora imati najmanje 6 karaktera.")]
            [DataType(DataType.Password)]
            [Display(Name = "Lozinka")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Potvrdite lozinku.")]
            [Compare("Password", ErrorMessage = "Lozinke se ne podudaraju.")]
            [DataType(DataType.Password)]
            [Display(Name = "Potvrda lozinke")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            var email = Input.Email.Trim();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Ime = Input.Ime.Trim(),
                Prezime = Input.Prezime.Trim()
            };

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return Page();
            }

            if (!await _roleManager.RoleExistsAsync("Klijent"))
            {
                var roleCreation = await _roleManager.CreateAsync(
                    new IdentityRole("Klijent"));

                if (!roleCreation.Succeeded)
                {
                    foreach (var error in roleCreation.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);

                    await _userManager.DeleteAsync(user);
                    return Page();
                }
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Klijent");

            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                await _userManager.DeleteAsync(user);
                return Page();
            }

            var postojeciKlijent = await _context.Klijenti
                .FirstOrDefaultAsync(k => k.ApplicationUserId == user.Id);

            if (postojeciKlijent == null)
            {
                var klijent = new Klijent
                {
                    Ime = user.Ime,
                    Prezime = user.Prezime,
                    Email = email,
                    Telefon = string.Empty,
                    Adresa = string.Empty,
                    ApplicationUserId = user.Id
                };

                _context.Klijenti.Add(klijent);

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception)
                {
                    await _userManager.DeleteAsync(user);

                    ModelState.AddModelError(
                        string.Empty,
                        "Došlo je do greške prilikom čuvanja podataka klijenta.");

                    return Page();
                }
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            return LocalRedirect(ReturnUrl);
        }
    }
}
