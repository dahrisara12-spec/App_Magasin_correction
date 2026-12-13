using System.ComponentModel.DataAnnotations;
using App_Magasin.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App_Magasin.Areas.Identity.Pages.Account
{
    // Page de connexion (atelier 5), adaptée en français.
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "L'email est obligatoire.")]
            [EmailAddress(ErrorMessage = "Email non valide.")]
            [Display(Name = "Email")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mot de passe")]
            public string Password { get; set; } = "";

            [Display(Name = "Se souvenir de moi")]
            public bool RememberMe { get; set; }
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ReturnUrl = returnUrl;

            if (!ModelState.IsValid) return Page();

            var resultat = await _signInManager.PasswordSignInAsync(
                Input.Email.Trim(), Input.Password, Input.RememberMe, lockoutOnFailure: false);

            if (resultat.Succeeded)
            {
                _logger.LogInformation("Connexion de {Email}.", Input.Email);
                return LocalRedirect(returnUrl);
            }

            if (resultat.IsLockedOut)
            {
                return RedirectToPage("./Lockout");   // compte désactivé par l'Admin
            }

            ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
            return Page();
        }
    }
}
