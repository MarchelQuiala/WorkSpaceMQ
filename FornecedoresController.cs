using BoutiqueElaph.Dados;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BoutiqueElaph.Web.Controllers
{
    public class FornecedoresController : Controller
    {
        private readonly BoutiqueElaphContext _context;

        public FornecedoresController(BoutiqueElaphContext context)
        {
            _context = context;
        }

        // ---------------- LISTA DE FORNECEDORES ----------------
        public async Task<IActionResult> Index()
        {
            var fornecedores = await _context.Fornecedores.ToListAsync();
            return View(fornecedores);
        }

        // ---------------- CRIAR FORNECEDOR ----------------
        // GET: Fornecedores/Criar
        public IActionResult Criar()
        {
            return View();
        }

        // POST: Fornecedores/Criar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(Fornecedor fornecedor)
        {
            // Validação de duplicidade
            bool emailDuplicado = !string.IsNullOrEmpty(fornecedor.Email) &&
                                  await _context.Fornecedores.AnyAsync(f => f.Email == fornecedor.Email);

            bool telefoneDuplicado = !string.IsNullOrEmpty(fornecedor.Telefone) &&
                                     await _context.Fornecedores.AnyAsync(f => f.Telefone == fornecedor.Telefone);

            if (emailDuplicado)
                ModelState.AddModelError("Email", "O email já está cadastrado");

            if (telefoneDuplicado)
                ModelState.AddModelError("Telefone", "O telefone já está cadastrado");

            if (!ModelState.IsValid)
                return View(fornecedor);

            // Salvar fornecedor
            fornecedor.DataCadastro = DateTime.Now;
            _context.Fornecedores.Add(fornecedor);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = $"Fornecedor '{fornecedor.Nome}' cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ---------------- EDITAR FORNECEDOR ----------------
        // GET: Fornecedores/Editar/5
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor == null) return NotFound();

            return View(fornecedor);
        }

        // POST: Fornecedores/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Fornecedor fornecedor)
        {
            if (id != fornecedor.FornecedorID) return NotFound();

            // Validação de duplicidade ignorando o próprio fornecedor
            bool emailDuplicado = !string.IsNullOrEmpty(fornecedor.Email) &&
                                  await _context.Fornecedores
                                      .AnyAsync(f => f.Email == fornecedor.Email && f.FornecedorID != id);

            bool telefoneDuplicado = !string.IsNullOrEmpty(fornecedor.Telefone) &&
                                     await _context.Fornecedores
                                         .AnyAsync(f => f.Telefone == fornecedor.Telefone && f.FornecedorID != id);

            if (emailDuplicado)
                ModelState.AddModelError("Email", "O email já está cadastrado");

            if (telefoneDuplicado)
                ModelState.AddModelError("Telefone", "O telefone já está cadastrado");

            if (!ModelState.IsValid)
                return View(fornecedor);

            try
            {
                _context.Update(fornecedor);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = $"Fornecedor '{fornecedor.Nome}' atualizado com sucesso!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FornecedorExists(fornecedor.FornecedorID))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------------- EXCLUIR FORNECEDOR ----------------
        // GET: Fornecedores/Excluir/5
        public async Task<IActionResult> Excluir(int? id)
        {
            if (id == null) return NotFound();

            var fornecedor = await _context.Fornecedores
                .FirstOrDefaultAsync(f => f.FornecedorID == id);

            if (fornecedor == null) return NotFound();

            return View(fornecedor);
        }

        // POST: Fornecedores/Excluir/5
        [HttpPost, ActionName("Excluir")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirConfirmado(int id)
        {
            var fornecedor = await _context.Fornecedores.FindAsync(id);
            if (fornecedor != null)
            {
                _context.Fornecedores.Remove(fornecedor);
                await _context.SaveChangesAsync();
                TempData["MensagemSucesso"] = $"Fornecedor '{fornecedor.Nome}' excluído com sucesso!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------------- MÉTODO PRIVADO ----------------
        private bool FornecedorExists(int id)
        {
            return _context.Fornecedores.Any(e => e.FornecedorID == id);
        }
    }
}
