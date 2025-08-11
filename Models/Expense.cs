using System.ComponentModel.DataAnnotations.Schema;

namespace TheSandooqAPI.Models
{
    public class Expense : ITransaction
    {
        public int Id { get; set; }
        public double Amount { get; set; }

        [NotMapped]
        public double CalculatedAmount { get => Amount * -1; set => Amount = value; }

        public int SandooqId { get; set; }
        public int CategoryId { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public virtual Category Category { get; set; } = null!;
        public virtual ApplicationUser Member { get; set; } = null!;
        public virtual Sandooq Sandooq { get; set; } = null!;
    }
}

