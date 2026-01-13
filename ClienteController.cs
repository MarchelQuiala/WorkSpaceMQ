using BoutiqueElaph.Dados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Web.Controllers
{
    public class ClientesController : Controller
    {
        private readonly BoutiqueElaphContext _context;

        public ClientesController(BoutiqueElaphContext context)
        {
            _context = context;
        }

        // ---------------- LISTA DE CLIENTES ----------------
        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return View(clientes);
        }

        // ---------------- CRIAR CLIENTE ----------------
        // GET
        public IActionResult Criar()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Cliente cliente)
        {
            // Verificar duplicidade
            bool emailDuplicado = await _context.Clientes.AnyAsync(c => c.Email == cliente.Email);
            bool telefoneDuplicado = await _context.Clientes.AnyAsync(c => c.Telefone == cliente.Telefone);

            if (emailDuplicado)
                ModelState.AddModelError("Email", "O email já está cadastrado");

            if (telefoneDuplicado)
                ModelState.AddModelError("Telefone", "O telefone já está cadastrado");

            if (!ModelState.IsValid)
                return View(cliente);

            cliente.DataCadastro = DateTime.Now;
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = $"Cliente '{cliente.Nome}' cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ---------------- EDITAR CLIENTE ----------------
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Cliente cliente)
        {
            if (id != cliente.ClienteID) return NotFound();

            bool emailDuplicado = await _context.Clientes.AnyAsync(c => c.Email == cliente.Email && c.ClienteID != id);
            bool telefoneDuplicado = await _context.Clientes.AnyAsync(c => c.Telefone == cliente.Telefone && c.ClienteID != id);

            if (emailDuplicado)
                ModelState.AddModelError("Email", "O email já está cadastrado");

            if (telefoneDuplicado)
                ModelState.AddModelError("Telefone", "O telefone já está cadastrado");

            if (!ModelState.IsValid)
                return View(cliente);

            _context.Update(cliente);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = $"Cliente '{cliente.Nome}' atualizado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ---------------- EXCLUIR CLIENTE ----------------
        public async Task<IActionResult> Excluir(int? id)
        {
            if (id == null) return NotFound();

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            return View(cliente);
        }

        [HttpPost, ActionName("Excluir")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirConfirmado(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = $"Cliente '{cliente.Nome}' excluído com sucesso!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
