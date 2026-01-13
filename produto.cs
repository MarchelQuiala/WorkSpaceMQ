
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace BoutiqueElaph.Dados
{
  // Entidade Produto
  public class Produto
{
    public int ProdutoID { get; set; }
    public string Nome { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
    public decimal PrecoVenda { get; set; }
    public int Estoque { get; set; }
    public int CategoriaID { get; set; }

    // Nullable para não travar o POST
    public Categoria? Categoria { get; set; }
    
    public DateTime DataCadastro { get; set; }

    [Required]
    public int FornecedorID { get; set; }
public Fornecedor? Fornecedor { get; set; } 

 
   public ICollection<EstoqueMovimento> EstoqueMovimentos { get; set; }
        = new List<EstoqueMovimento>();

}
}