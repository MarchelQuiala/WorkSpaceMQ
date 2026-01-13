using BoutiqueElaph.Dados;
using BoutiqueElaph.Negocio;
using BoutiqueElaph.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Web.Controllers
{
    public class CompraController : Controller
    {
        private readonly CompraService _compraService;
        private readonly BoutiqueElaphContext _context;

        public CompraController(CompraService compraService, BoutiqueElaphContext context)
        {
            _compraService = compraService;
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var compras = await _compraService.ListarComprasAsync();

            var model = compras.Select(c => new CompraViewModel
            {
                CompraID = c.CompraID,
                FornecedorID = c.FornecedorID,
                NomeFornecedor = c.Fornecedor?.Nome ?? "[Fornecedor não encontrado]",
                DataCompra = c.DataCompra,
                Status = c.Status ?? "Sem status"
            }).ToList();

            return View(model);
        }

        // ================= DETALHES =================
        public async Task<IActionResult> Detalhes(int id)
        {
            var compra = await _compraService.GetByIdAsync(id);
            if (compra == null) return NotFound();

            var model = new CompraViewModel
            {
                CompraID = compra.CompraID,
                FornecedorID = compra.FornecedorID,
                NomeFornecedor = compra.Fornecedor?.Nome ?? "[Fornecedor não encontrado]",
                DataCompra = compra.DataCompra,
                Status = compra.Status ?? "Sem status",
                Itens = compra.Itens.Select(i => new ItemCompraViewModel
                {
                    ProdutoID = i.ProdutoID,
                    NomeProduto = i.Produto?.Nome ?? "[Produto não encontrado]",
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList()
            };

            return View(model);
        }

        // ================= CRIAR (GET) =================
        public async Task<IActionResult> Criar()
        {
            ViewBag.Fornecedores = await _context.Fornecedores.ToListAsync();
            ViewBag.Produtos = await _context.Produtos.ToListAsync();
            return View(new CompraViewModel());
        }

        // ================= CRIAR (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(CompraViewModel model)
        {
            if (!ModelState.IsValid || model.Itens.Count == 0)
            {
                ViewBag.Fornecedores = await _context.Fornecedores.ToListAsync();
                ViewBag.Produtos = await _context.Produtos.ToListAsync();
                ModelState.AddModelError("", "Adicione pelo menos um item à compra.");
                return View(model);
            }

            var itensCompra = model.Itens.Select(i => new ItemCompra
            {
                ProdutoID = i.ProdutoID,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList();

            var compra = new Compra
            {
                FornecedorID = model.FornecedorID,
                DataCompra = model.DataCompra,
                Status = model.Status,
                Itens = itensCompra
            };

            await _compraService.CriarCompraAsync(compra);

            TempData["MensagemSucesso"] = "Compra registrada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ================= FINALIZAR =================
        [HttpPost]
        public async Task<IActionResult> Finalizar(int id)
        {
            await _compraService.FinalizarCompraAsync(id);
            TempData["MensagemSucesso"] = "Compra finalizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ================= CANCELAR =================
        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            await _compraService.CancelarCompraAsync(id);
            TempData["MensagemSucesso"] = "Compra cancelada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
