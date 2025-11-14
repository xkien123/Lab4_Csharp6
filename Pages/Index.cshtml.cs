using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab4.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        if (Request.Cookies.ContainsKey("authToken"))
        {
            return RedirectToPage("/Products");
        }
        return RedirectToPage("/Login");
    }
}
