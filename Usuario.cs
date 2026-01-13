using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BoutiqueElaph.Dados
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public int UsuarioID { get; set; }

        [Required]
        public int FuncionarioID { get; set; }

        [ForeignKey("FuncionarioID")]
        public virtual Funcionario Funcionario { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string SenhaHash { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string NivelAcesso { get; set; }  = null!;// Ex: "Admin", "Vendedor", "Gerente"
    }
}
