using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BoutiqueElaph.Dados
{
    public class Cliente
    {
        public int ClienteID { get; set; }

        [Required(ErrorMessage = "O nome do cliente é obrigatório")]
        [StringLength(100)]
        public string Nome { get; set; } = null!;

        [Required(ErrorMessage = "Telefone é obrigatório")]
        [StringLength(20)]
        public string Telefone { get; set; } = null!;

        [EmailAddress]
        public string Email { get; set; } = null!;

        [StringLength(200)]
        public string Endereco { get; set; } = null!;

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        // Relacionamento
        public ICollection<Venda> Vendas { get; set; } = new List<Venda>();
    }
}
 