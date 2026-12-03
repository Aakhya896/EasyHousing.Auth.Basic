using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using EasyHousing.Auth.Basic1.Helpers;
using EasyHousing.Auth.Basic.Helpers;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Email { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public string Message { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        bool isValid =
            ExcelHelper.ValidateUser(
                Email,
                Password);

        if (isValid)
        {
            return RedirectToPage(
                "/Dashboard");
        }

        Message = "Invalid Credentials";

        return Page();
    }
}