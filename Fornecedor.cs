
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BoutiqueElaph.Dados
{
 public class Fornecedor
{
    public int FornecedorID { get; set; }

    [Required(ErrorMessage = "O nome do fornecedor é obrigatório")]
    [StringLength(100)]
    public string Nome { get; set; } = null!;

    [StringLength(20)]
    public string? Telefone { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(200)]
    public string? Endereco { get; set; }

    public DateTime DataCadastro { get; set; } = DateTime.Now;

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}


}

