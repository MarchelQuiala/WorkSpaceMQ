using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BoutiqueElaph.Dados
{
    public class Venda
    {
        public int VendaID { get; set; }

        [Required]
        public int ClienteID { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public DateTime DataVenda { get; set; } = DateTime.Now;

         public string Status { get; set; } = "Pendente";

        public ICollection<ItemVenda> Itens { get; set; } = new List<ItemVenda>();

         // Relacionamento com pagamentos
        public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();
    }
}
