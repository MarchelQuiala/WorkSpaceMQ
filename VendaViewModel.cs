using BoutiqueElaph.Dados;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace BoutiqueElaph.Web.ViewModels
{
    // ======================= Venda =======================
    public class VendaViewModel
    {
        public int VendaID { get; set; }

        [Required(ErrorMessage = "Selecione o cliente")]
        public int ClienteID { get; set; }
        public string NomeCliente { get; set; } = "";

        public DateTime DataVenda { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pendente";

        // Lista de itens da venda
        public List<ItemVendaViewModel> Itens { get; set; } = new List<ItemVendaViewModel>();

        // Lista de pagamentos realizados
        public List<PagamentoViewModel> Pagamentos { get; set; } = new List<PagamentoViewModel>();

        // Total da venda
        public decimal TotalVenda => Itens.Sum(i => i.Quantidade * i.PrecoUnitario);

        // Total pago
        public decimal TotalPago => Pagamentos.Sum(p => p.Valor);

        // Saldo restante
        public decimal Saldo => TotalVenda - TotalPago;
    }

    // ======================= ItemVenda =======================
    public class ItemVendaViewModel
    {
        [Required]
        public int ProdutoID { get; set; }

        public string NomeProduto { get; set; } = "";

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
        public decimal PrecoUnitario { get; set; }
    }

    // ======================= Pagamento =======================
    public class PagamentoViewModel
    {
        public int PagamentoID { get; set; }

        [Required]
        public int VendaID { get; set; }

        [Required(ErrorMessage = "Informe o método de pagamento")]
        public string Metodo { get; set; } = "";

        [Required(ErrorMessage = "Informe o valor")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero")]
        public decimal Valor { get; set; }

        public DateTime DataPagamento { get; set; } = DateTime.Now;
    }
}
