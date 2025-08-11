using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TheSandooqAPI.Models
{
    public class Income : ITransaction
    {
        public int Id { get; set; }

        [Display(Name = "المبلغ")]
        [Required(ErrorMessage = "يجب ادخال المبلغ")]
        [DataType(DataType.Currency, ErrorMessage = "يجب ادخال رقم")]
        public double Amount { get; set; }

        [NotMapped]
        public double CalculatedAmount { get => Amount; set => Amount = value; }

        [Display(Name = "الفئة")]
        [Required(ErrorMessage = "يجب اختيار الفئة")]
        public virtual Category Category { get; set; } = null!;

        [Display(Name = "العضو")]
        [Required(ErrorMessage = "يجب اختيار العضو")]
        public virtual ApplicationUser Member { get; set; } = null!;

        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public int SandooqId { get; set; }
        public int CategoryId { get; set; }

        public virtual Sandooq Sandooq { get; set; } = null!;
    }
}

