using System.ComponentModel.DataAnnotations;

namespace TheSandooqAPI.Models
{
    public class Sandooq
    {
        public int Id { get; set; }
        public string CreatorId { get; set; } = string.Empty;

        [Display(Name = "المدير")]
        public virtual ApplicationUser Creator { get; set; } = null!;
        public virtual ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();

        [Display(Name = "اسم الصندوق")]
        [Required(ErrorMessage = "يجب ادخال اسم للصندوق")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "القسط الشهري")]
        [Required(ErrorMessage = "يجب ادخال قيمة القسط الشهري")]
        public double MonthlyPayment { get; set; }

        public double MaxInvestmentPercentage { get; set; }
        public virtual ICollection<Income> Incomes { get; set; } = new List<Income>();
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

        public double GetTotalIncomes(string userId = "")
        {
            double totalIncomes = 0;
            if (Incomes == null || !Incomes.Any() || (!string.IsNullOrEmpty(userId) && !Incomes.Any(i => i.Member.Id.Equals(userId))))
            {
                return totalIncomes;
            }

            if (!string.IsNullOrEmpty(userId))
            {
                foreach (Income i in Incomes.Where(i => i.Member.Id.Equals(userId)))
                {
                    totalIncomes += i.Amount;
                }
            }
            else
            {
                foreach (Income i in Incomes)
                {
                    totalIncomes += i.Amount;
                }
            }

            return totalIncomes;
        }

        public double GetTotalExpenses(string userId = "")
        {
            double totalExpenses = 0;
            if (Expenses == null || !Expenses.Any() || (!string.IsNullOrEmpty(userId) && !Expenses.Any(i => i.Member.Id.Equals(userId))))
            {
                return totalExpenses;
            }

            if (!string.IsNullOrEmpty(userId))
            {
                foreach (Expense e in Expenses.Where(i => i.Member.Id.Equals(userId)))
                {
                    totalExpenses += e.Amount;
                }
            }
            else
            {
                foreach (Expense e in Expenses)
                {
                    totalExpenses += e.Amount;
                }
            }

            return totalExpenses;
        }

        public double GetBalance(string userId = "")
        {
            return GetTotalIncomes(userId) - GetTotalExpenses(userId);
        }

        public double GetAvailableBalance(string userId = "")
        {
            double availableBalance = Incomes.Sum(i => i.Amount) - Expenses.Sum(e => e.Amount);
            
            if (string.IsNullOrEmpty(userId))
            {
                foreach (Income i in Incomes)
                {
                    if (i.Category.MainCategoryType.HasValue && i.Category.MainCategoryType == MainCategories.DPI)
                    {
                        availableBalance -= i.Amount;
                    }
                }
                return availableBalance;
            }

            foreach (Income i in Incomes)
            {
                if (i.Category.MainCategoryType.HasValue && i.Category.MainCategoryType == MainCategories.DPI && !i.Member.Id.Equals(userId))
                {
                    availableBalance -= i.Amount;
                }
            }
            return availableBalance;
        }

        public double GetMemberBalance(string memberId)
        {
            double availableBalance =
                Incomes.Where(i => i.Member.Id == memberId).Sum(i => i.Amount)
                -
                Expenses.Where(i => i.Member.Id == memberId).Sum(e => e.Amount);

            return availableBalance;
        }

        public double GetTotalAmountByCategory(int categoryId, string userId = "")
        {
            double totalAmount = 0;
            Category? category = Categories.FirstOrDefault(c => c.Id == categoryId);
            if (category == null)
            {
                return totalAmount;
            }

            if (category.IsIncome)
            {
                if (string.IsNullOrEmpty(userId))
                {
                    foreach (Income i in Incomes)
                    {
                        if (i.Category.MainCategoryType.HasValue && i.Category.Id == categoryId)
                        {
                            totalAmount += i.Amount;
                        }
                    }
                }
                else
                {
                    foreach (Income i in Incomes)
                    {
                        if (i.Category.MainCategoryType.HasValue && i.Category.Id == categoryId && i.Member.Id.Equals(userId))
                        {
                            totalAmount += i.Amount;
                        }
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(userId))
                {
                    foreach (Expense e in Expenses)
                    {
                        if (e.Category.MainCategoryType.HasValue && e.Category.Id == categoryId)
                        {
                            totalAmount += e.Amount;
                        }
                    }
                }
                else
                {
                    foreach (Expense e in Expenses)
                    {
                        if (e.Category.MainCategoryType.HasValue && e.Category.Id == categoryId && e.Member.Id.Equals(userId))
                        {
                            totalAmount += e.Amount;
                        }
                    }
                }
            }

            return totalAmount;
        }

        public double GetTotalAmountByMainCategory(MainCategories mainCategory, string userId = "")
        {
            double totalAmount = 0;
            Category? category = Categories.FirstOrDefault(c => c.MainCategoryType == mainCategory);
            if (category == null)
            {
                return totalAmount;
            }

            if (category.IsIncome)
            {
                if (string.IsNullOrEmpty(userId))
                {
                    foreach (Income i in Incomes)
                    {
                        if (i.Category.MainCategoryType.HasValue && i.Category.MainCategoryType == mainCategory)
                        {
                            totalAmount += i.Amount;
                        }
                    }
                }
                else
                {
                    foreach (Income i in Incomes)
                    {
                        if (i.Category.MainCategoryType.HasValue && i.Category.MainCategoryType == mainCategory && i.Member.Id.Equals(userId))
                        {
                            totalAmount += i.Amount;
                        }
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(userId))
                {
                    foreach (Expense e in Expenses)
                    {
                        if (e.Category.MainCategoryType.HasValue && e.Category.MainCategoryType == mainCategory)
                        {
                            totalAmount += e.Amount;
                        }
                    }
                }
                else
                {
                    foreach (Expense e in Expenses)
                    {
                        if (e.Category.MainCategoryType.HasValue && e.Category.MainCategoryType == mainCategory && e.Member.Id.Equals(userId))
                        {
                            totalAmount += e.Amount;
                        }
                    }
                }
            }

            return totalAmount;
        }

        public double GetRepaymentRate(string userId = "")
        {
            Category? paymentCat = Categories.FirstOrDefault(c => c.MainCategoryType == MainCategories.PYM);
            Category? loanCat = Categories.FirstOrDefault(c => c.MainCategoryType == MainCategories.LON);
            
            if (paymentCat == null || loanCat == null)
            {
                return 100;
            }

            double totalPayments = GetTotalAmountByCategory(paymentCat.Id, userId);
            double totalLoans = GetTotalAmountByCategory(loanCat.Id, userId);
            
            if (totalLoans == 0)
            {
                return 100;
            }
            else if (totalPayments == 0)
            {
                return 0;
            }
            else
            {
                return totalPayments / totalLoans * 100;
            }
        }
    }

    /// <summary>
    /// Types Of Main categories in all sandooqs:
    /// قسط - PYM
    /// وديعة - DPI
    /// سداد - PAY
    /// عائد استثماري - IVI
    /// سلفة - LON
    /// سحب وديعة - DPE
    /// سحب اصول - ALL
    /// استثمار - IVE
    /// زكاة - ZKH
    /// </summary>
    public enum MainCategories
    {
        PYM,
        DPI,
        PAY,
        IVI,
        LON,
        DPE,
        ALL,
        IVE,
        ZKH
    }
}

