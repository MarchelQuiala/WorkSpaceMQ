using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class ProdutoService
    {
        private readonly BoutiqueElaphContext _context;

        public ProdutoService(BoutiqueElaphContext context)
        {
            _context = context;
        }

        // Listar produtos
        public async Task<List<Produto>> ListarAsync(string? nome, int? categoriaId, string? ordenarPor)
        {
            var query = _context.Produtos
                .Include(p => p.Categoria)
                .Include(p => p.Fornecedor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
                query = query.Where(p => p.Nome.Contains(nome));

            if (categoriaId.HasValue)
                query = query.Where(p => p.CategoriaID == categoriaId);

            query = ordenarPor switch
            {
                "preco" => query.OrderBy(p => p.PrecoVenda),
                "estoque" => query.OrderBy(p => p.Estoque),
                "data" => query.OrderByDescending(p => p.DataCadastro),
                _ => query.OrderBy(p => p.ProdutoID)
            };

            return await query.ToListAsync();
        }

        // Obter produto
        public async Task<Produto?> ObterAsync(int id)
        {
            return await _context.Produtos
                .Include(p => p.EstoqueMovimentos)
                .FirstOrDefaultAsync(p => p.ProdutoID == id);
        }

        // Criar produto
        public async Task CriarAsync(Produto produto)
        {
            produto.DataCadastro = DateTime.Now;

            // Garantir estoque inicial >= 0
            if (produto.Estoque < 0)
                produto.Estoque = 0;

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            // Registrar movimento inicial
            if (produto.Estoque > 0)
            {
                var movimento = new EstoqueMovimento
                {
                    ProdutoID = produto.ProdutoID,
                    Tipo = "ATUALIZAÇÃO",
                    Quantidade = produto.Estoque,
                    Origem = "Cadastro do produto",
                    DataMovimento = DateTime.Now
                };
                _context.EstoqueMovimentos.Add(movimento);
                await _context.SaveChangesAsync();
            }
        }

        // Atualizar produto
        public async Task AtualizarAsync(Produto produto)
        {
            var original = await _context.Produtos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProdutoID == produto.ProdutoID);

            if (original == null)
                throw new Exception("Produto não encontrado");

            // Garantir que estoque não fique negativo
            if (produto.Estoque < 0)
                produto.Estoque = 0;

            // Atualizar produto
            produto.DataCadastro = original.DataCadastro;
            _context.Update(produto);
            await _context.SaveChangesAsync();

            // Registrar movimento se o estoque mudou
            int diferenca = produto.Estoque - original.Estoque;
            if (diferenca != 0)
            {
                var movimento = new EstoqueMovimento
                {
                    ProdutoID = produto.ProdutoID,
                    Tipo = "ATUALIZAÇÃO", // Sempre ATUALIZAÇÃO
                    Quantidade = Math.Abs(diferenca), // Valor sempre positivo
                    Origem = "Atualização de estoque via Produto",
                    DataMovimento = DateTime.Now
                };
                _context.EstoqueMovimentos.Add(movimento);
                await _context.SaveChangesAsync();
            }
        }
    }
}

