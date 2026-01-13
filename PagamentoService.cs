using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class PagamentoService
    {
        private readonly BoutiqueElaphContext _context;

        public PagamentoService(BoutiqueElaphContext context)
        {
            _context = context;
        }

        // Listar pagamentos de uma venda
        public async Task<List<Pagamento>> ListarPorVendaAsync(int vendaId)
        {
            return await _context.Pagamentos
                .Where(p => p.VendaID == vendaId)
                .ToListAsync();
        }

        // Criar pagamento
        public async Task CriarPagamentoAsync(Pagamento pagamento)
        {
            pagamento.DataPagamento = DateTime.Now;
            _context.Pagamentos.Add(pagamento);
            await _context.SaveChangesAsync();
        }
    }
}
