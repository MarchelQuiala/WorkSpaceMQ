using BoutiqueElaph.Dados;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Negocio
{
    public class ClienteService
    {
        private readonly BoutiqueElaphContext _context;

        public ClienteService(BoutiqueElaphContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> GetAllAsync()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? ignoreId = null)
        {
            return await _context.Clientes.AnyAsync(c => c.Email == email && (!ignoreId.HasValue || c.ClienteID != ignoreId.Value));
        }

        public async Task<bool> TelefoneExistsAsync(string telefone, int? ignoreId = null)
        {
            return await _context.Clientes.AnyAsync(c => c.Telefone == telefone && (!ignoreId.HasValue || c.ClienteID != ignoreId.Value));
        }

        public async Task AddAsync(Cliente cliente)
        {
            cliente.DataCadastro = DateTime.Now;
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }
    }
}
