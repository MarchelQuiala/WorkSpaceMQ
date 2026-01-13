using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoutiqueElaph.Dados
{
    [Table("Funcionarios")]
    public class Funcionario
    {
        [Key]
        [Column("FuncionarioID")]
        public int FuncionarioID { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("Nome")]
        public string Nome { get; set; } = null!;

        [MaxLength(50)]
        [Column("Cargo")]
        public string Cargo { get; set; } = null!;

        [MaxLength(20)]
        [Column("Telefone")]
        public string Telefone { get; set; } = null!;

        [MaxLength(100)]
        [Column("Email")]
        public string Email { get; set; } = null!;

        // Navegação para o usuário (1 Funcionario → 1 Usuario)
        public virtual Usuario Usuario { get; set; } = null!;

        // Caso queira relacionar vendas ou compras feitas pelo funcionário
        // public virtual ICollection<Venda> Vendas { get; set; }
        // public virtual ICollection<Compra> Compras { get; set; }
    }
}
