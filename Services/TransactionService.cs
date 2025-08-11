using Microsoft.EntityFrameworkCore;
using TheSandooqAPI.Data;
using TheSandooqAPI.DTOs;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;

        public TransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<TransactionResponse>>> GetSandooqTransactionsAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Incomes).ThenInclude(i => i.Member)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Member)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<List<TransactionResponse>>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId && !sandooq.Members.Any(m => m.Id == userId))
                {
                    return new ApiResponse<List<TransactionResponse>>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var transactions = new List<TransactionResponse>();

                // Add incomes
                transactions.AddRange(sandooq.Incomes.Select(i => new TransactionResponse
                {
                    Id = i.Id,
                    Amount = i.Amount,
                    CategoryName = i.Category.Name,
                    MemberName = i.Member.FullName,
                    TransactionDate = i.TransactionDate,
                    IsIncome = true
                }));

                // Add expenses
                transactions.AddRange(sandooq.Expenses.Select(e => new TransactionResponse
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    CategoryName = e.Category.Name,
                    MemberName = e.Member.FullName,
                    TransactionDate = e.TransactionDate,
                    IsIncome = false
                }));

                // Sort by date descending
                transactions = transactions.OrderByDescending(t => t.TransactionDate).ToList();

                return new ApiResponse<List<TransactionResponse>>
                {
                    Success = true,
                    Data = transactions,
                    Message = "تم جلب المعاملات بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<TransactionResponse>>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب المعاملات",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<List<TransactionResponse>>> GetSandooqIncomesAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Incomes).ThenInclude(i => i.Member)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<List<TransactionResponse>>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId && !sandooq.Members.Any(m => m.Id == userId))
                {
                    return new ApiResponse<List<TransactionResponse>>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var incomes = sandooq.Incomes.Select(i => new TransactionResponse
                {
                    Id = i.Id,
                    Amount = i.Amount,
                    CategoryName = i.Category.Name,
                    MemberName = i.Member.FullName,
                    TransactionDate = i.TransactionDate,
                    IsIncome = true
                }).OrderByDescending(i => i.TransactionDate).ToList();

                return new ApiResponse<List<TransactionResponse>>
                {
                    Success = true,
                    Data = incomes,
                    Message = "تم جلب الإيرادات بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<TransactionResponse>>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب الإيرادات",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<List<TransactionResponse>>> GetSandooqExpensesAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Member)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<List<TransactionResponse>>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId && !sandooq.Members.Any(m => m.Id == userId))
                {
                    return new ApiResponse<List<TransactionResponse>>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var expenses = sandooq.Expenses.Select(e => new TransactionResponse
                {
                    Id = e.Id,
                    Amount = e.Amount,
                    CategoryName = e.Category.Name,
                    MemberName = e.Member.FullName,
                    TransactionDate = e.TransactionDate,
                    IsIncome = false
                }).OrderByDescending(e => e.TransactionDate).ToList();

                return new ApiResponse<List<TransactionResponse>>
                {
                    Success = true,
                    Data = expenses,
                    Message = "تم جلب المصروفات بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<TransactionResponse>>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب المصروفات",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<TransactionResponse>> AddIncomeAsync(int sandooqId, AddIncomeRequest request, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "غير مصرح لك بإضافة معاملات لهذا الصندوق"
                    };
                }

                var category = await _context.Categories.FindAsync(request.CategoryId);
                if (category == null || category.SandooqId != sandooqId)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "الفئة غير موجودة"
                    };
                }

                if (!category.IsIncome)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "الفئة المحددة ليست فئة دخل"
                    };
                }

                if (category.IsRequireMember && string.IsNullOrEmpty(request.MemberId))
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = $"الفئة ({category.Name}) تتطلب اختيار عضو"
                    };
                }

                if (!category.IsRequireMember)
                {
                    // Distribute income among all members
                    int membersCount = sandooq.Members.Count;
                    if (membersCount == 0)
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "لا يوجد أعضاء في الصندوق"
                        };
                    }

                    double amountPerMember = request.Amount / membersCount;
                    var incomes = new List<Income>();

                    foreach (var member in sandooq.Members)
                    {
                        var income = new Income
                        {
                            Amount = amountPerMember,
                            CategoryId = request.CategoryId,
                            SandooqId = sandooqId,
                            TransactionDate = request.TransactionDate,
                            Member = member,
                            Category = category,
                            Sandooq = sandooq
                        };
                        incomes.Add(income);
                    }

                    _context.Incomes.AddRange(incomes);
                    await _context.SaveChangesAsync();

                    return new ApiResponse<TransactionResponse>
                    {
                        Success = true,
                        Data = new TransactionResponse
                        {
                            Id = incomes.First().Id,
                            Amount = request.Amount,
                            CategoryName = category.Name,
                            MemberName = "جميع الأعضاء",
                            TransactionDate = request.TransactionDate,
                            IsIncome = true
                        },
                        Message = "تمت اضافة دخل بنجاح"
                    };
                }
                else
                {
                    var member = await _context.ApplicationUsers.FindAsync(request.MemberId);
                    if (member == null)
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "العضو غير موجود"
                        };
                    }

                    if (!sandooq.Members.Any(m => m.Id == member.Id))
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "العضو ليس عضواً في الصندوق"
                        };
                    }

                    var income = new Income
                    {
                        Amount = request.Amount,
                        CategoryId = request.CategoryId,
                        SandooqId = sandooqId,
                        TransactionDate = request.TransactionDate,
                        Member = member,
                        Category = category,
                        Sandooq = sandooq
                    };

                    _context.Incomes.Add(income);
                    await _context.SaveChangesAsync();

                    return new ApiResponse<TransactionResponse>
                    {
                        Success = true,
                        Data = new TransactionResponse
                        {
                            Id = income.Id,
                            Amount = income.Amount,
                            CategoryName = category.Name,
                            MemberName = member.FullName,
                            TransactionDate = income.TransactionDate,
                            IsIncome = true
                        },
                        Message = "تمت اضافة دخل بنجاح"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<TransactionResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إضافة الدخل",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<TransactionResponse>> AddExpenseAsync(int sandooqId, AddExpenseRequest request, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "غير مصرح لك بإضافة معاملات لهذا الصندوق"
                    };
                }

                var category = await _context.Categories.FindAsync(request.CategoryId);
                if (category == null || category.SandooqId != sandooqId)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "الفئة غير موجودة"
                    };
                }

                if (category.IsIncome)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "الفئة المحددة ليست فئة مصروف"
                    };
                }

                if (category.IsRequireMember && string.IsNullOrEmpty(request.MemberId))
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = $"الفئة ({category.Name}) تتطلب اختيار عضو"
                    };
                }

                // Business rule validations
                if (category.MainCategoryType == MainCategories.DPE && !string.IsNullOrEmpty(request.MemberId))
                {
                    double memberTotalDepositsIncomes = sandooq.GetTotalAmountByMainCategory(MainCategories.DPI, request.MemberId);
                    double memberTotalDepositsExpenses = sandooq.GetTotalAmountByCategory(request.CategoryId, request.MemberId);
                    double memberAvailableDeposit = memberTotalDepositsIncomes - memberTotalDepositsExpenses;
                    
                    if (memberAvailableDeposit < request.Amount)
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "مجموع ودائع العضو المتاحة اقل من المبلغ المطلوب"
                        };
                    }
                }

                if (sandooq.GetBalance() < request.Amount)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "رصيد الصندوق لا يسمح بالسحب"
                    };
                }

                if (sandooq.GetAvailableBalance(request.MemberId) < request.Amount)
                {
                    return new ApiResponse<TransactionResponse>
                    {
                        Success = false,
                        Message = "رصيد الصندوق يحتوي على ودائع لا يمكن سحبها الا من صاحبها"
                    };
                }

                if (!category.IsRequireMember)
                {
                    // Distribute expense among all members
                    int membersCount = sandooq.Members.Count;
                    if (membersCount == 0)
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "لا يوجد أعضاء في الصندوق"
                        };
                    }

                    double amountPerMember = request.Amount / membersCount;
                    var expenses = new List<Expense>();

                    foreach (var member in sandooq.Members)
                    {
                        var expense = new Expense
                        {
                            Amount = amountPerMember,
                            CategoryId = request.CategoryId,
                            SandooqId = sandooqId,
                            TransactionDate = request.TransactionDate,
                            Member = member,
                            Category = category,
                            Sandooq = sandooq
                        };
                        expenses.Add(expense);
                    }

                    _context.Expenses.AddRange(expenses);
                    await _context.SaveChangesAsync();

                    return new ApiResponse<TransactionResponse>
                    {
                        Success = true,
                        Data = new TransactionResponse
                        {
                            Id = expenses.First().Id,
                            Amount = request.Amount,
                            CategoryName = category.Name,
                            MemberName = "جميع الأعضاء",
                            TransactionDate = request.TransactionDate,
                            IsIncome = false
                        },
                        Message = "تمت اضافة مصروف بنجاح"
                    };
                }
                else
                {
                    var member = await _context.ApplicationUsers.FindAsync(request.MemberId);
                    if (member == null)
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "العضو غير موجود"
                        };
                    }

                    if (!sandooq.Members.Any(m => m.Id == member.Id))
                    {
                        return new ApiResponse<TransactionResponse>
                        {
                            Success = false,
                            Message = "العضو ليس عضواً في الصندوق"
                        };
                    }

                    var expense = new Expense
                    {
                        Amount = request.Amount,
                        CategoryId = request.CategoryId,
                        SandooqId = sandooqId,
                        TransactionDate = request.TransactionDate,
                        Member = member,
                        Category = category,
                        Sandooq = sandooq
                    };

                    _context.Expenses.Add(expense);
                    await _context.SaveChangesAsync();

                    return new ApiResponse<TransactionResponse>
                    {
                        Success = true,
                        Data = new TransactionResponse
                        {
                            Id = expense.Id,
                            Amount = expense.Amount,
                            CategoryName = category.Name,
                            MemberName = member.FullName,
                            TransactionDate = expense.TransactionDate,
                            IsIncome = false
                        },
                        Message = "تمت اضافة مصروف بنجاح"
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<TransactionResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إضافة المصروف",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse> DeleteTransactionAsync(int transactionId, bool isIncome, string userId)
        {
            try
            {
                if (isIncome)
                {
                    var income = await _context.Incomes
                        .Include(i => i.Sandooq)
                        .FirstOrDefaultAsync(i => i.Id == transactionId);

                    if (income == null)
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = "المعاملة غير موجودة"
                        };
                    }

                    if (income.Sandooq.CreatorId != userId)
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = "غير مصرح لك بحذف هذه المعاملة"
                        };
                    }

                    _context.Incomes.Remove(income);
                }
                else
                {
                    var expense = await _context.Expenses
                        .Include(e => e.Sandooq)
                        .FirstOrDefaultAsync(e => e.Id == transactionId);

                    if (expense == null)
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = "المعاملة غير موجودة"
                        };
                    }

                    if (expense.Sandooq.CreatorId != userId)
                    {
                        return new ApiResponse
                        {
                            Success = false,
                            Message = "غير مصرح لك بحذف هذه المعاملة"
                        };
                    }

                    _context.Expenses.Remove(expense);
                }

                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "تم حذف المعاملة بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "حدث خطأ أثناء حذف المعاملة",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<CategoryDto>> AddCategoryAsync(int sandooqId, AddCategoryRequest request, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs.FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<CategoryDto>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse<CategoryDto>
                    {
                        Success = false,
                        Message = "غير مصرح لك بإضافة فئات لهذا الصندوق"
                    };
                }

                var category = new Category
                {
                    Name = request.Name,
                    IsIncome = request.IsIncome,
                    IsRequireMember = request.IsRequireMember,
                    SandooqId = sandooqId,
                    Sandooq = sandooq
                };

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                var response = new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name,
                    IsIncome = category.IsIncome,
                    IsRequireMember = category.IsRequireMember,
                    MainCategoryType = category.MainCategoryType?.ToString()
                };

                return new ApiResponse<CategoryDto>
                {
                    Success = true,
                    Data = response,
                    Message = "تم اضافة الفئة بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryDto>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إضافة الفئة",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<List<CategoryDto>>> GetSandooqCategoriesAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<List<CategoryDto>>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId && !sandooq.Members.Any(m => m.Id == userId))
                {
                    return new ApiResponse<List<CategoryDto>>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var categories = sandooq.Categories.Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    IsIncome = c.IsIncome,
                    IsRequireMember = c.IsRequireMember,
                    MainCategoryType = c.MainCategoryType?.ToString()
                }).ToList();

                return new ApiResponse<List<CategoryDto>>
                {
                    Success = true,
                    Data = categories,
                    Message = "تم جلب الفئات بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CategoryDto>>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب الفئات",
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}

