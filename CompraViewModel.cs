using BoutiqueElaph.Dados;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BoutiqueElaph.Web.ViewModels
{
    public class CompraViewModel
    {
        public int CompraID { get; set; }

        [Required(ErrorMessage = "Selecione o fornecedor")]
        public int FornecedorID { get; set; }

        public string NomeFornecedor { get; set; } = "[Fornecedor não encontrado]";

        public DateTime DataCompra { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pendente";

        public List<ItemCompraViewModel> Itens { get; set; } = new List<ItemCompraViewModel>();
    }

    public class ItemCompraViewModel
    {
        [Required(ErrorMessage = "Selecione o produto")]
        public int ProdutoID { get; set; }

        public string NomeProduto { get; set; } = "[Produto não encontrado]";

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }

        [Required]
        public decimal PrecoUnitario { get; set; }
    }

    
}


