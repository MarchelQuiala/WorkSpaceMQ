namespace BoutiqueElaph.Dados
{
    public class ItemVenda
    {
        public int ItemVendaID { get; set; }

        public int VendaID { get; set; }
        public Venda Venda { get; set; } = null!;

        public int ProdutoID { get; set; }
        public Produto Produto { get; set; } = null!;

        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
