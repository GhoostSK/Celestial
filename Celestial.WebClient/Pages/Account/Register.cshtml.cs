using Celestial.WebClient.Services.Authentication;
using Celestial.WebClient.Services.DTO;
using Celestial.WebClient.Services.Extensions;
using Celestial.WebClient.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Celestial.WebClient.Pages.Account;

public class RegisterModel(IAccountService accountService, IUserSessionService userSession) : PageModel
{
    public string CurrentLanguage { get; private set; } = GetCurrentLang.Execute();

    [BindProperty] public RegisterReqDto Input { get; set; } = new();

    public string? ErrorMessage { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        CurrentLanguage = GetCurrentLang.Execute();

        if (!ModelState.IsValid)
            return Page();

        Input.Language = CurrentLanguage;

        var result = await accountService.RegisterAsync(Input);

        if (result.HasError)
        {
            ErrorMessage = result.ErrorMessage;
            return Page();
        }

        // تأیید شماره تلفن فعلاً غیرفعال است، پس کاربر بلافاصله وارد حساب خود می‌شود
        var login = await accountService.LoginAsync(new LoginReqDto
        {
            Language = CurrentLanguage,
            UserName = Input.UserName,
            Password = Input.Password,
            RememberMe = true
        });

        if (login.HasError || string.IsNullOrWhiteSpace(login.Token))
            return RedirectToPage("/Account/Login");

        await userSession.SignInAsync(login.Token, true);

        return RedirectToPage("/Index");
    }
}
