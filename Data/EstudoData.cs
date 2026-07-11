using SiteEstudoTeste.Models;

namespace SiteEstudoTeste.Data
{
    public class EstudoData
    {
        public EstudoModel ObterDados()
        {
            EstudoModel dado = new EstudoModel();
            
            for (int i = 1; i <= 500;i++)
            {
                dado.Numeros.Add(i);
            }
            return dado;
        }
    }
}