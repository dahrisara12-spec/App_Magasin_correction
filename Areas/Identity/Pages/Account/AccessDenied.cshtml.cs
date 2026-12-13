using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App_Magasin.Areas.Identity.Pages.Account
{
    // Affichée quand le rôle de l'utilisateur ne permet pas d'ouvrir une page.
    public class AccessDeniedModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
