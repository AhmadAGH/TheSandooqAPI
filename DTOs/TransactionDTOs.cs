using System.ComponentModel.DataAnnotations;

namespace TheSandooqAPI.DTOs
{
    public class AddIncomeRequest
    {
        [Required(ErrorMessage = "يجب ادخال المبلغ")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "يجب اختيار الفئة")]
        public int CategoryId { get; set; }

        public string? MemberId { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;
    }

    public class AddExpenseRequest
    {
        [Required(ErrorMessage = "يجب ادخال المبلغ")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "يجب اختيار الفئة")]
        public int CategoryId { get; set; }

        public string? MemberId { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;
    }

    public class TransactionResponse
    {
        public int Id { get; set; }
        public double Amount { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public bool IsIncome { get; set; }
    }

    public class AddCategoryRequest
    {
        [Required(ErrorMessage = "يجب ادخال اسم الفئة")]
        public string Name { get; set; } = string.Empty;

        public bool IsRequireMember { get; set; }

        public bool IsIncome { get; set; }
    }
}

