namespace TheSandooqAPI.Models
{
    public interface ITransaction
    {
        int Id { get; set; }
        double Amount { get; set; }
        double CalculatedAmount { get; set; }
        Category Category { get; set; }
        ApplicationUser Member { get; set; }
        DateTime TransactionDate { get; set; }
        int SandooqId { get; set; }
        int CategoryId { get; set; }
        Sandooq Sandooq { get; set; }
    }
}

