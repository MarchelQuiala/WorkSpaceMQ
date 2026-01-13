using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class CompraService
    {
        private readonly BoutiqueElaphContext _context;
        private readonly EstoqueService _estoqueService;

        public CompraService(BoutiqueElaphContext context, EstoqueService estoqueService)
        {
            _context = context;
            _estoqueService = estoqueService;
        }

        public async Task<List<Compra>> ListarComprasAsync()
        {
            return await _context.Compras
                .Include(c => c.Fornecedor)
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .ToListAsync();
        }

        public async Task<Compra?> GetByIdAsync(int id)
        {
            return await _context.Compras
                .Include(c => c.Fornecedor)
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(c => c.CompraID == id);
        }

        public async Task CriarCompraAsync(Compra compra)
        {
            compra.Status = "Pendente";
            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();
        }

        public async Task FinalizarCompraAsync(int compraId)
        {
            var compra = await GetByIdAsync(compraId);
            if (compra == null) throw new Exception("Compra não encontrada");

            foreach (var item in compra.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoID);
                if (produto == null) continue;

                // Atualiza estoque do produto
                produto.Estoque += item.Quantidade;

                // Cria movimento de entrada
                var movimento = new EstoqueMovimento
                {
                    ProdutoID = item.ProdutoID,
                    Tipo = "ENTRADA",
                    Quantidade = item.Quantidade,
                    Origem = $"Compra #{compra.CompraID}",
                    DataMovimento = DateTime.Now
                };
                await _estoqueService.RegistrarMovimentoAsync(movimento);
            }

            compra.Status = "Finalizada";
            await _context.SaveChangesAsync();
        }

        public async Task CancelarCompraAsync(int compraId)
        {
            var compra = await GetByIdAsync(compraId);
            if (compra == null) throw new Exception("Compra não encontrada");

            compra.Status = "Cancelada";
            await _context.SaveChangesAsync();
        }
    }
}
