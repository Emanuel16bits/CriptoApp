using CriptoBackend.Models;
using CriptoBackend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CriptoBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CriptoYaService _criptoYa;

        public TransactionsController(AppDbContext context, CriptoYaService criptoYa)
        {
            _context = context;
            _criptoYa = criptoYa;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            var transactions = await _context.Transactions.OrderByDescending(t => t.DateTime).ToListAsync();
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        [HttpPost]
        public async Task<ActionResult<Transaction>> PostTransaction([FromBody] TransactionRequest request)
        {
            if (request.CryptoAmount <= 0)
                return BadRequest("La cantidad debe ser mayor a 0");

            if (request.Action != "purchase" && request.Action != "sale")
                return BadRequest("La acción debe ser 'purchase' o 'sale'");

            string normalizedCode = CriptoYaService.NormalizeCryptoCode(request.CryptoCode);

            if (request.Action == "sale")
            {
                var totalBought = await _context.Transactions
                    .Where(t => (t.CryptoCode.ToLower() == normalizedCode || t.CryptoCode.ToLower() == request.CryptoCode.ToLower()) && t.Action == "purchase")
                    .SumAsync(t => t.CryptoAmount);

                var totalSold = await _context.Transactions
                    .Where(t => (t.CryptoCode.ToLower() == normalizedCode || t.CryptoCode.ToLower() == request.CryptoCode.ToLower()) && t.Action == "sale")
                    .SumAsync(t => t.CryptoAmount);

                var available = totalBought - totalSold;

                if (available < request.CryptoAmount)
                    return BadRequest($"No tienes suficiente {request.CryptoCode}. Tienes {available}");
            }

            decimal price = await _criptoYa.GetPrice(normalizedCode);
            decimal totalMoney = request.CryptoAmount * price;

            var transaction = new Transaction
            {
                CryptoCode = request.CryptoCode,
                Action = request.Action,
                CryptoAmount = request.CryptoAmount,
                Money = totalMoney,
                DateTime = request.DateTime
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchTransaction(int id, [FromBody] TransactionPatchRequest request)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return NotFound();

            if (request.Action != null && request.Action != "purchase" && request.Action != "sale")
                return BadRequest("La acción debe ser 'purchase' o 'sale'");

            if (request.CryptoAmount.HasValue && request.CryptoAmount.Value <= 0)
                return BadRequest("La cantidad debe ser mayor a 0");

            if (request.Money.HasValue && request.Money.Value < 0)
                return BadRequest("El monto no puede ser negativo");

            if (request.CryptoCode != null)
                transaction.CryptoCode = request.CryptoCode;
            if (request.Action != null)
                transaction.Action = request.Action;
            if (request.CryptoAmount.HasValue)
                transaction.CryptoAmount = request.CryptoAmount.Value;
            if (request.Money.HasValue)
                transaction.Money = request.Money.Value;
            if (request.DateTime.HasValue)
                transaction.DateTime = request.DateTime.Value;

            await _context.SaveChangesAsync();

            return Ok(transaction);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return NotFound();

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class TransactionRequest
    {
        public string? CryptoCode { get; set; }
        public string? Action { get; set; }
        public decimal CryptoAmount { get; set; }
        public DateTime DateTime { get; set; }
    }

    public class TransactionPatchRequest
    {
        public string? CryptoCode { get; set; }
        public string? Action { get; set; }
        public decimal? CryptoAmount { get; set; }
        public decimal? Money { get; set; }
        public DateTime? DateTime { get; set; }
    }
}
