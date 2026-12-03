using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EasyHousing.Auth.Basic.Models;
using EasyHousing.Auth.Basic.Helpers;

public class RegisterModel : PageModel
{
    [BindProperty]
    public string Name { get; set; }

    [BindProperty]
    public string Email { get; set; }

    [BindProperty]
    public string Password { get; set; }

    public string Message { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
{
    User user = new User
    {
        Name = Name,
        Email = Email,
        Password = Password,
        Role = "User",
    };

    ExcelHelper.SaveUser(user);

    Message = "Registration Successful";
}
}