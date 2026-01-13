using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoutiqueElaph.Dados
{

      [Table("EstoqueMovimentos")] // aponta para a tabela correta
    public class EstoqueMovimento
    {
        [Key]
        public int MovimentoID { get; set; }

        [Required]
        public int ProdutoID { get; set; }

        [Required]
        [MaxLength(10)]
        public string Tipo { get; set; } = ""; // "ENTRADA" ou "SAÍDA"

        [Required]
        public int Quantidade { get; set; }

        [MaxLength(100)]
        public string Origem { get; set; } = ""; // Ex: "Compra #1", "Venda #5"

        [Required]
        public DateTime DataMovimento { get; set; } = DateTime.Now;

        // Relacionamento
        [ForeignKey("ProdutoID")]
        public Produto? Produto { get; set; }
    }
}
