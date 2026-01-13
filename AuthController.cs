using BoutiqueElaph.Dados;
using BoutiqueElaph.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

public class AuthController : Controller
{
    private readonly BoutiqueElaphContext _context;

    public AuthController(BoutiqueElaphContext context)
    {
        _context = context;
    }

    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

       var usuario = await _context.Usuarios
    .SingleOrDefaultAsync(u => u.Username == model.Username);

if (usuario == null)
{
    ModelState.AddModelError("", "Usuário não encontrado");
    return View(model);
}


        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, usuario.Funcionario?.Nome ?? usuario.Username),
            new Claim(ClaimTypes.Role, usuario.NivelAcesso)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Dashboard");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
