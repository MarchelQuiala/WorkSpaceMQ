using System;
using System.ComponentModel.DataAnnotations;

namespace BoutiqueElaph.Dados
{
    public class Pagamento
    {
        public int PagamentoID { get; set; }

        [Required]
        public int VendaID { get; set; }
        public Venda Venda { get; set; } = null!;

        [Required]
        public decimal Valor { get; set; }

        [Required]
        public string Metodo { get; set; } = "Dinheiro";

        public DateTime DataPagamento { get; set; } = DateTime.Now;
    }
}
