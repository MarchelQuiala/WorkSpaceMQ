namespace BoutiqueElaph.Dados
{
    public class ItemCompra
    {
        public int ItemCompraID { get; set; }

        public int CompraID { get; set; }
        public Compra Compra { get; set; } = null!;

        public int ProdutoID { get; set; }
        public Produto Produto { get; set; } = null!;

        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
