using System.ComponentModel.DataAnnotations;

namespace TheSandooqAPI.Models
{
    public class ApplicationUser
    {
        public string Id { get; set; } = string.Empty; // This will store the Firebase UID

        [Display(Name = "الاسم")]
        public string FullName { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; } = false;

        public virtual ICollection<Sandooq> CreatedSandooqs { get; set; } = new List<Sandooq>();
        public virtual ICollection<Sandooq> Sandooqs { get; set; } = new List<Sandooq>();
        public virtual ICollection<Income> Incomes { get; set; } = new List<Income>();
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}

