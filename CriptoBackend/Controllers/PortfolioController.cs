using CriptoBackend.Models;
using CriptoBackend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CriptoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CriptoYaService _criptoYa;

        public PortfolioController(AppDbContext context, CriptoYaService criptoYa)
        {
            _context = context;
            _criptoYa = criptoYa;
        }

        [HttpGet]
        public async Task<ActionResult<PortfolioResponse>> GetPortfolio()
        {
            var transactions = await _context.Transactions.ToListAsync();

            var balances = transactions
                .GroupBy(t => t.CryptoCode.ToLower())
                .Select(g => new
                {
                    CryptoCode = g.Key,
                    Amount = g.Sum(t => t.Action == "purchase" ? t.CryptoAmount : -t.CryptoAmount)
                })
                .Where(b => b.Amount > 0)
                .ToList();

            decimal[] prices = await Task.WhenAll(balances.Select(b => _criptoYa.GetPrice(b.CryptoCode)));

            var items = balances
                .Select((b, i) => new PortfolioItem
                {
                    CryptoCode = b.CryptoCode,
                    Amount = b.Amount,
                    Price = prices[i],
                    Total = b.Amount * prices[i]
                })
                .ToList();

            return Ok(new PortfolioResponse
            {
                Items = items,
                GrandTotal = items.Sum(i => i.Total)
            });
        }
    }

    public class PortfolioItem
    {
        public string CryptoCode { get; set; } = "";
        public decimal Amount { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }

    public class PortfolioResponse
    {
        public List<PortfolioItem> Items { get; set; } = new();
        public decimal GrandTotal { get; set; }
    }
}
