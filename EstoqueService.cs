using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class EstoqueService
    {
        private readonly BoutiqueElaphContext _context;

        public EstoqueService(BoutiqueElaphContext context)
        {
            _context = context;
        }

        // Registrar movimento manual
        public async Task RegistrarMovimentoAsync(EstoqueMovimento movimento)
        {
            _context.EstoqueMovimentos.Add(movimento);
            await _context.SaveChangesAsync();
        }

        // Histórico de movimentos (produtoId=0 para todos)
        public async Task<List<EstoqueMovimento>> ListarMovimentosAsync(int produtoId)
        {
            var query = _context.EstoqueMovimentos.Include(m => m.Produto).AsQueryable();
            if (produtoId != 0) query = query.Where(m => m.ProdutoID == produtoId);

            return await query.OrderByDescending(m => m.DataMovimento).ToListAsync();
        }

        // Estoque atual de um produto
      public async Task<int> ObterEstoqueAtualAsync(int produtoId)
{
    return await _context.EstoqueMovimentos
        .Where(m => m.ProdutoID == produtoId)
        .SumAsync(m => (m.Tipo == "ENTRADA" || m.Tipo == "ATUALIZAÇÃO") ? m.Quantidade : -m.Quantidade);
}


        // ================= Novo =================
        // Inicializa movimentos para produtos já existentes
        public async Task InicializarProdutosExistentesAsync()
        {
            var produtos = await _context.Produtos.ToListAsync();

            foreach (var produto in produtos)
            {
                var existeMovimento = await _context.EstoqueMovimentos
                    .AnyAsync(m => m.ProdutoID == produto.ProdutoID);

                if (!existeMovimento && produto.Estoque > 0)
                {
                    var movimento = new EstoqueMovimento
                    {
                        ProdutoID = produto.ProdutoID,
                        Tipo = "ENTRADA",
                        Quantidade = produto.Estoque,
                        Origem = "Inicialização",
                        DataMovimento = DateTime.Now
                    };
                    _context.EstoqueMovimentos.Add(movimento);
                }
            }

            await _context.SaveChangesAsync();
        }

        // Sincroniza Produto.Estoque com o total de movimentos
        public async Task SincronizarEstoqueProdutosAsync()
        {
            var produtos = await _context.Produtos.ToListAsync();

            foreach (var produto in produtos)
            {
                var totalMovimentos = await ObterEstoqueAtualAsync(produto.ProdutoID);
                produto.Estoque = totalMovimentos;
            }

            await _context.SaveChangesAsync();
        }

        public async Task InicializarMovimentosAsync()
{
    var produtos = await _context.Produtos.ToListAsync();

    foreach (var p in produtos)
    {
        // Ignora produtos que já possuem movimento
        var existeMovimento = await _context.EstoqueMovimentos.AnyAsync(m => m.ProdutoID == p.ProdutoID);
        if (!existeMovimento)
        {
            // Cria movimento inicial com a quantidade que estava no estoque
            var movimento = new EstoqueMovimento
            {
                ProdutoID = p.ProdutoID,
                Tipo = "ENTRADA",
                Quantidade = p.Estoque,
                Origem = "Inicialização de estoque",
                DataMovimento = DateTime.Now
            };
            _context.EstoqueMovimentos.Add(movimento);
        }
    }

    await _context.SaveChangesAsync();
}

    }
}


