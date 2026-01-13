using BoutiqueElaph.Dados;
using BoutiqueElaph.Negocio;
using BoutiqueElaph.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoutiqueElaph.Web.Controllers
{
    public class PagamentoController : Controller
    {
        private readonly PagamentoService _pagamentoService;
        private readonly BoutiqueElaphContext _context;

        public PagamentoController(PagamentoService pagamentoService, BoutiqueElaphContext context)
        {
            _pagamentoService = pagamentoService;
            _context = context;
        }

        // GET: Formulário de pagamento para uma venda
        public async Task<IActionResult> Criar(int vendaId)
        {
            var venda = await _context.Vendas
                .Include(v => v.Cliente)
                .Include(v => v.Itens)
                .Include(v => v.Pagamentos)
                .FirstOrDefaultAsync(v => v.VendaID == vendaId);

            if (venda == null) return NotFound();

            var totalVenda = venda.Itens.Sum(i => i.Quantidade * i.PrecoUnitario);
            var totalPago = venda.Pagamentos.Sum(p => p.Valor);

            var model = new PagamentoViewModel
            {
                VendaID = venda.VendaID
            };

            ViewBag.NomeCliente = venda.Cliente.Nome;
            ViewBag.TotalVenda = totalVenda;
            ViewBag.TotalPago = totalPago;
            ViewBag.Saldo = totalVenda - totalPago;

            return View(model);
        }

        // POST: Criar pagamento
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(PagamentoViewModel model)
        {
            // Buscar venda e totais
            var venda = await _context.Vendas
                .Include(v => v.Itens)
                .Include(v => v.Pagamentos)
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(v => v.VendaID == model.VendaID);

            if (venda == null) return NotFound();

            var totalVenda = venda.Itens.Sum(i => i.Quantidade * i.PrecoUnitario);
            var totalPago = venda.Pagamentos.Sum(p => p.Valor);
            var saldo = totalVenda - totalPago;

            // Atualizar ViewBag
            ViewBag.NomeCliente = venda.Cliente.Nome;
            ViewBag.TotalVenda = totalVenda;
            ViewBag.TotalPago = totalPago;
            ViewBag.Saldo = saldo;

            // Validar modelo
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // VALIDAR: pagamento não pode ser maior que o saldo
            if (model.Valor > saldo)
            {
                ModelState.AddModelError("Valor", $"O valor não pode ser maior que o saldo restante: {saldo:C}");
                return View(model);
            }

            // Criar pagamento
            var pagamento = new Pagamento
            {
                VendaID = model.VendaID,
                Metodo = model.Metodo,
                Valor = model.Valor,
                DataPagamento = model.DataPagamento
            };

            await _pagamentoService.CriarPagamentoAsync(pagamento);

            TempData["MensagemSucesso"] = "Pagamento registrado com sucesso!";
            return RedirectToAction("Detalhes", "Venda", new { id = model.VendaID });
        }
    }
}
