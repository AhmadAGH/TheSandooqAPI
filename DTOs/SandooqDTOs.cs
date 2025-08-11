using System.ComponentModel.DataAnnotations;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.DTOs
{
    public class CreateSandooqRequest
    {
        [Required(ErrorMessage = "يجب ادخال اسم للصندوق")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب ادخال قيمة القسط الشهري")]
        public double MonthlyPayment { get; set; }

        public double MaxInvestmentPercentage { get; set; }
    }

    public class UpdateSandooqRequest
    {
        [Required(ErrorMessage = "يجب ادخال اسم للصندوق")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب ادخال قيمة القسط الشهري")]
        public double MonthlyPayment { get; set; }

        public double MaxInvestmentPercentage { get; set; }
    }

    public class SandooqSummaryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double MonthlyPayment { get; set; }
        public double MaxInvestmentPercentage { get; set; }

        public double TotalBalance { get; set; }
        public double AvailableBalance { get; set; }
        public double TotalIncomes { get; set; }
        public double TotalExpenses { get; set; }
        public double RepaymentRate { get; set; }
        public int MemberCount { get; set; }
        public string CreatorId { get; set; } = string.Empty;
        public List<CategoryAmountDto> CategoryBreakdown { get; set; } = new List<CategoryAmountDto>();
    }

    public class SandooqDetailsResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double MonthlyPayment { get; set; }
        public double MaxInvestmentPercentage { get; set; }
        public double TotalBalance { get; set; }
        public double AvailableBalance { get; set; }
        public double TotalIncomes { get; set; }
        public double TotalExpenses { get; set; }
        public double RepaymentRate { get; set; }
        public string CreatorId { get; set; } = string.Empty;
        public List<MemberSummaryDto> Members { get; set; } = new List<MemberSummaryDto>();
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public List<CategoryAmountDto> CategoryBreakdown { get; set; } = new List<CategoryAmountDto>();
        public List<Income> Incomes { get; set; } = new List<Income>();
        public List<Expense> Expenses { get; set; } =  new List<Expense>();
    }

    public class CategoryAmountDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsMainCategory { get; set; }
        public bool IsIncome { get; set; }
        public double Amount { get; set; }
    }

    public class MemberSummaryDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public double Balance { get; set; }
        public double TotalIncomes { get; set; }
        public double TotalExpenses { get; set; }
        public double RepaymentRate { get; set; }
        public bool IsVerified { get; set; }
        public List<CategoryAmountDto> CategoryBreakdown { get; set; } = new List<CategoryAmountDto>();
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsRequireMember { get; set; }
        public bool IsIncome { get; set; }
        public string? MainCategoryType { get; set; }
    }
}

