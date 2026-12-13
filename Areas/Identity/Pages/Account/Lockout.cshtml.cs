using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App_Magasin.Areas.Identity.Pages.Account
{
    // Affichée quand un compte désactivé essaie de se connecter.
    [AllowAnonymous]
    public class LockoutModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
