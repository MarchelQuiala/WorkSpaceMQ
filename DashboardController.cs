using Microsoft.AspNetCore.Mvc;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        var nomeUsuario = User.Identity?.Name ?? "Usuário";
        ViewBag.NomeUsuario = nomeUsuario;
        return View();
    }
}
