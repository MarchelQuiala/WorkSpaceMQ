using BoutiqueElaph.Dados;
using BoutiqueElaph.Negocio;
using BoutiqueElaph.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Web.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly ProdutoService _service;
        private readonly EstoqueService _estoqueService;
        private readonly BoutiqueElaphContext _context;

        public ProdutosController(
            ProdutoService service,
            EstoqueService estoqueService,
            BoutiqueElaphContext context)
        {
            _service = service;
            _estoqueService = estoqueService;
            _context = context;
        }

        public async Task<IActionResult> Index(string? nome, int? categoriaId, string? ordenarPor)
        {
            ViewBag.Categorias = await _context.Categorias.ToListAsync();
            var produtos = await _service.ListarAsync(nome, categoriaId, ordenarPor);
            return View(produtos);
        }

        public IActionResult Criar()
        {
            ViewBag.Categorias = _context.Categorias.ToList();
            ViewBag.Fornecedores = _context.Fornecedores.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Produto produto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = _context.Categorias.ToList();
                ViewBag.Fornecedores = _context.Fornecedores.ToList();
                return View(produto);
            }

            await _service.CriarAsync(produto);

            // Registrar movimento de entrada inicial
            if (produto.Estoque > 0)
            {
                var movimento = new EstoqueMovimento
                {
                    ProdutoID = produto.ProdutoID,
                    Tipo = "ENTRADA",
                    Quantidade = produto.Estoque,
                    Origem = "Cadastro de Produto",
                    DataMovimento = DateTime.Now
                };
                await _estoqueService.RegistrarMovimentoAsync(movimento);
            }

            TempData["MensagemSucesso"] = "Produto cadastrado com sucesso!";
            return RedirectToAction(nameof(Index));
        }

// GET: Editar
public async Task<IActionResult> Editar(int id)
{
    var produto = await _service.ObterAsync(id); // método que busca o produto pelo ID
    if (produto == null) return NotFound();

    ViewBag.Categorias = _context.Categorias.ToList();
    ViewBag.Fornecedores = _context.Fornecedores.ToList();
    return View(produto);
}

// POST: Editar
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Editar(Produto produto)
{
    if (!ModelState.IsValid)
    {
        ViewBag.Categorias = _context.Categorias.ToList();
        ViewBag.Fornecedores = _context.Fornecedores.ToList();
        return View(produto);
    }

    await _service.AtualizarAsync(produto);
    TempData["MensagemSucesso"] = "Produto atualizado!";
    return RedirectToAction(nameof(Index));
}



    }
}

