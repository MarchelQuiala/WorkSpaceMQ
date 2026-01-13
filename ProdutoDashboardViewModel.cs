using BoutiqueElaph.Dados; // Para usar Produto

namespace BoutiqueElaph.Web.Models
{
    public class ProdutoDashboardViewModel
    {
        public int TotalProdutos { get; set; }
        public int TotalCategorias { get; set; }
        public Produto? ProdutoMaisRecente { get; set; } // Nullable para evitar erro se não houver produtos
    }
}

