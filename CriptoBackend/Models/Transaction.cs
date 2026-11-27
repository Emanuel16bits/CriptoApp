using Microsoft.EntityFrameworkCore;

namespace CriptoBackend.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public string CryptoCode { get; set; }
        public string Action { get; set; }

        [Precision(18, 8)]
        public decimal CryptoAmount { get; set; }

        [Precision(18, 8)]
        public decimal Money { get; set; }
        public DateTime DateTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}