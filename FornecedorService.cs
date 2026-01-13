using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class FornecedorService
    {
        private readonly BoutiqueElaphContext _context;

        public FornecedorService(BoutiqueElaphContext context)
        {
            _context = context;
        }

        public async Task<List<Fornecedor>> ListarTodosAsync() =>
            await _context.Fornecedores.ToListAsync();

        public async Task<Fornecedor?> GetByIdAsync(int id) =>
            await _context.Fornecedores.FindAsync(id);

        public async Task<bool> ExisteDuplicidadeAsync(Fornecedor fornecedor) =>
            await _context.Fornecedores.AnyAsync(f =>
                (f.Email == fornecedor.Email || f.Telefone == fornecedor.Telefone) &&
                f.FornecedorID != fornecedor.FornecedorID);

        public async Task CriarAsync(Fornecedor fornecedor)
        {
            fornecedor.DataCadastro = DateTime.Now;
            _context.Fornecedores.Add(fornecedor);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Fornecedor fornecedor)
        {
            _context.Fornecedores.Update(fornecedor);
            await _context.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var f = await GetByIdAsync(id);
            if (f != null)
            {
                _context.Fornecedores.Remove(f);
                await _context.SaveChangesAsync();
            }
        }
    }
}
