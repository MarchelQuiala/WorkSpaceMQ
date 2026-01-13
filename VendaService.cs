using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class VendaService
    {
        private readonly BoutiqueElaphContext _context;
        private readonly EstoqueService _estoqueService;

        public VendaService(BoutiqueElaphContext context, EstoqueService estoqueService)
        {
            _context = context;
            _estoqueService = estoqueService;
        }

        public async Task<List<Venda>> ListarVendasAsync()
        {
            return await _context.Vendas
                .Include(v => v.Cliente)
                .Include(v => v.Itens)
                .ThenInclude(i => i.Produto)
                .ToListAsync();
        }

        public async Task<Venda?> GetByIdAsync(int id)
        {
            return await _context.Vendas
                .Include(v => v.Cliente)
                .Include(v => v.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(v => v.VendaID == id);
        }

        public async Task CriarVendaAsync(Venda venda)
        {
            venda.Status = "Pendente";
            _context.Vendas.Add(venda);
            await _context.SaveChangesAsync();
        }

        public async Task FinalizarVendaAsync(int vendaId)
        {
            var venda = await GetByIdAsync(vendaId);
            if (venda == null) throw new Exception("Venda não encontrada");

            foreach (var item in venda.Itens)
            {
                var produto = await _context.Produtos.FindAsync(item.ProdutoID);
                if (produto == null) throw new Exception($"Produto {item.ProdutoID} não encontrado");

                // Verifica estoque suficiente
                if (item.Quantidade > produto.Estoque)
                    throw new Exception($"Não é possível vender {item.Quantidade} unidades de {produto.Nome}. Estoque disponível: {produto.Estoque}");

                // Atualiza estoque do produto
                produto.Estoque -= item.Quantidade;

                // Cria movimento de saída
                var movimento = new EstoqueMovimento
                {
                    ProdutoID = item.ProdutoID,
                    Tipo = "SAÍDA",
                    Quantidade = item.Quantidade,
                    Origem = $"Venda #{venda.VendaID}",
                    DataMovimento = DateTime.Now
                };
                await _estoqueService.RegistrarMovimentoAsync(movimento);
            }

            venda.Status = "Finalizada";
            await _context.SaveChangesAsync();
        }

        public async Task CancelarVendaAsync(int vendaId)
        {
            var venda = await GetByIdAsync(vendaId);
            if (venda == null) throw new Exception("Venda não encontrada");

            venda.Status = "Cancelada";
            await _context.SaveChangesAsync();
        }
    }
}



