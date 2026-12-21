using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Youssef_Hayani_Mounir.Models;

namespace Youssef_Hayani_Mounir.Controllers;

public class AccountController : Controller
{
    private const string EmailTest = "y.hayani@hotmail.com";
    private const string MotDePasseTest = "123456";

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!string.Equals(model.Email, EmailTest, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(model.MotDePasse, MotDePasseTest, StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "L'adresse e-mail ou le mot de passe est incorrect.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, EmailTest),
            new(ClaimTypes.Email, EmailTest)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
