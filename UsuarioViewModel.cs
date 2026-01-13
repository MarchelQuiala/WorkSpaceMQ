
namespace BoutiqueElaph.Web.ViewModels
{

public class LoginViewModel
{
    public string Username { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class UsuarioViewModel
{
    public int UsuarioID { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string NivelAcesso { get; set; } = "Admin";
}
}
