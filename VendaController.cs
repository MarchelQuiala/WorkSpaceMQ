using BoutiqueElaph.Dados;
using BoutiqueElaph.Negocio;
using BoutiqueElaph.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Web.Controllers
{
    public class VendaController : Controller
    {
        private readonly VendaService _vendaService;
        private readonly BoutiqueElaphContext _context;

        public VendaController(VendaService vendaService, BoutiqueElaphContext context)
        {
            _vendaService = vendaService;
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var vendas = await _vendaService.ListarVendasAsync();

            var model = vendas.Select(v => new VendaViewModel
            {
                VendaID = v.VendaID,
                ClienteID = v.ClienteID,
                NomeCliente = v.Cliente.Nome,
                DataVenda = v.DataVenda,
                Status = v.Status,
                Itens = v.Itens.Select(i => new ItemVendaViewModel
                {
                    ProdutoID = i.ProdutoID,
                    NomeProduto = i.Produto?.Nome ?? "",
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList(),
                Pagamentos = v.Pagamentos.Select(p => new PagamentoViewModel
                {
                    PagamentoID = p.PagamentoID,
                    VendaID = p.VendaID,
                    Metodo = p.Metodo,
                    Valor = p.Valor,
                    DataPagamento = p.DataPagamento
                }).ToList()
            }).ToList();

            return View(model);
        }

        // ================= DETALHES =================
        public async Task<IActionResult> Detalhes(int id)
        {
            var venda = await _context.Vendas
                .Include(v => v.Cliente)
                .Include(v => v.Itens)
                    .ThenInclude(i => i.Produto)
                .Include(v => v.Pagamentos)
                .FirstOrDefaultAsync(v => v.VendaID == id);

            if (venda == null) return NotFound();

            var model = new VendaViewModel
            {
                VendaID = venda.VendaID,
                ClienteID = venda.ClienteID,
                NomeCliente = venda.Cliente.Nome,
                DataVenda = venda.DataVenda,
                Status = venda.Status,
                Itens = venda.Itens.Select(i => new ItemVendaViewModel
                {
                    ProdutoID = i.ProdutoID,
                    NomeProduto = i.Produto?.Nome ?? "",
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList(),
                Pagamentos = venda.Pagamentos.Select(p => new PagamentoViewModel
                {
                    PagamentoID = p.PagamentoID,
                    VendaID = p.VendaID,
                    Metodo = p.Metodo,
                    Valor = p.Valor,
                    DataPagamento = p.DataPagamento
                }).ToList()
            };

            return View(model);
        }

        // ================= CRIAR =================
        public async Task<IActionResult> Criar()
        {
            ViewBag.Clientes = await _context.Clientes.ToListAsync();
            ViewBag.Produtos = await _context.Produtos.ToListAsync();
            return View(new VendaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(VendaViewModel model)
        {
            if (!ModelState.IsValid || model.Itens.Count == 0)
            {
                ViewBag.Clientes = await _context.Clientes.ToListAsync();
                ViewBag.Produtos = await _context.Produtos.ToListAsync();
                ModelState.AddModelError("", "Adicione pelo menos um item à venda.");
                return View(model);
            }

            var itensVenda = model.Itens.Select(i => new ItemVenda
            {
                ProdutoID = i.ProdutoID,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario
            }).ToList();

            var venda = new Venda
            {
                ClienteID = model.ClienteID,
                DataVenda = model.DataVenda,
                Status = model.Status,
                Itens = itensVenda
            };

            await _vendaService.CriarVendaAsync(venda);

            TempData["MensagemSucesso"] = "Venda registrada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ================= FINALIZAR =================
        [HttpPost]
        public async Task<IActionResult> Finalizar(int id)
        {
            await _vendaService.FinalizarVendaAsync(id);
            TempData["MensagemSucesso"] = "Venda finalizada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ================= CANCELAR =================
        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            await _vendaService.CancelarVendaAsync(id);
            TempData["MensagemSucesso"] = "Venda cancelada com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}

