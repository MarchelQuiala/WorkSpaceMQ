using System;
using System.Collections.Generic;

namespace BoutiqueElaph.Dados
{
    public class Compra
    {
        public int CompraID { get; set; }

        public int FornecedorID { get; set; }
        public Fornecedor Fornecedor { get; set; } = null!;

        public DateTime DataCompra { get; set; } = DateTime.Now;

         public string Status { get; set; } = "Pendente";

        public ICollection<ItemCompra> Itens { get; set; } = new List<ItemCompra>();

             public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();
    }
}
