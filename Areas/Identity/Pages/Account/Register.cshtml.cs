using System.ComponentModel.DataAnnotations;
using App_Magasin.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App_Magasin.Areas.Identity.Pages.Account
{
    // Page d'inscription (atelier 5). Le compte créé n'a aucun rôle :
    // l'Admin lui en attribue un depuis la page Employés.
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(UserManager<ApplicationUser> userManager,
                             SignInManager<ApplicationUser> signInManager,
                             ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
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
            [StringLength(100, MinimumLength = 6, ErrorMessage = "Au moins 6 caractères.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mot de passe")]
            public string Password { get; set; } = "";

            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Les deux mots de passe ne correspondent pas.")]
            [Display(Name = "Confirmer le mot de passe")]
            public string ConfirmPassword { get; set; } = "";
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

            var email = Input.Email.Trim();
            var utilisateur = new ApplicationUser { UserName = email, Email = email };

            var resultat = await _userManager.CreateAsync(utilisateur, Input.Password);
            if (resultat.Succeeded)
            {
                _logger.LogInformation("Nouveau compte créé : {Email} (sans rôle).", email);
                await _signInManager.SignInAsync(utilisateur, isPersistent: false);
                return LocalRedirect(returnUrl);
            }

            foreach (var erreur in resultat.Errors)
            {
                ModelState.AddModelError(string.Empty, erreur.Description);
            }
            return Page();
        }
    }
}
