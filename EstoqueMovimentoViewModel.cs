using System;

namespace BoutiqueElaph.Web.ViewModels
{
    public class EstoqueMovimentoViewModel
    {
        public int MovimentoID { get; set; }
        public int ProdutoID { get; set; }
        public string NomeProduto { get; set; } = "";
        public string Tipo { get; set; } = "";
        public int Quantidade { get; set; }
        public string Origem { get; set; } = "";
        public DateTime DataMovimento { get; set; }
    }

    public class EstoqueAtualViewModel
    {
        public int ProdutoID { get; set; }
        public string NomeProduto { get; set; } = "";
        public int QuantidadeAtual { get; set; }
    }
}
