using BoutiqueElaph.Negocio;
using BoutiqueElaph.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BoutiqueElaph.Web.Controllers
{
    public class EstoqueController : Controller
    {
        private readonly EstoqueService _estoqueService;

        public EstoqueController(EstoqueService estoqueService)
        {
            _estoqueService = estoqueService;
        }

        // Estoque atual
        public async Task<IActionResult> Index()
        {
            var movimentos = await _estoqueService.ListarMovimentosAsync(0);
            var viewModel = movimentos
                .GroupBy(m => m.ProdutoID)
                .Select(g => new EstoqueAtualViewModel
                {
                    ProdutoID = g.Key,
                    NomeProduto = g.First().Produto?.Nome ?? "[Produto não encontrado]",
                    QuantidadeAtual = g.Sum(m => (m.Tipo == "ENTRADA" || m.Tipo == "ATUALIZAÇÃO") ? m.Quantidade : -m.Quantidade)

                })
                .ToList();

            return View(viewModel);
        }

        // Histórico de um produto
        public async Task<IActionResult> Historico(int produtoId)
        {
            var movimentos = await _estoqueService.ListarMovimentosAsync(produtoId);
            var viewModel = movimentos.Select(m => new EstoqueMovimentoViewModel
            {
                MovimentoID = m.MovimentoID,
                ProdutoID = m.ProdutoID,
                NomeProduto = m.Produto?.Nome ?? "[Produto não encontrado]",
                Tipo = m.Tipo,
                Quantidade = m.Quantidade,
                Origem = m.Origem,
                DataMovimento = m.DataMovimento
            }).ToList();

            return View(viewModel);
        }
    }
}
