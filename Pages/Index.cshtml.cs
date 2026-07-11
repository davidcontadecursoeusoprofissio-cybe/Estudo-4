using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SiteEstudoTeste.Data;
using SiteEstudoTeste.Models;

namespace SiteEstudoTeste.Pages;

public class IndexModel : PageModel
{

    private readonly EstudoData serviço = new EstudoData();

    public EstudoModel dado { get; set; }


    public void OnGet()
    {
        dado = serviço.ObterDados();
    }
}
