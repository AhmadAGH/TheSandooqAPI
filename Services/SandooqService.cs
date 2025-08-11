using Microsoft.EntityFrameworkCore;
using TheSandooqAPI.Data;
using TheSandooqAPI.DTOs;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.Services
{
    public class SandooqService : ISandooqService
    {
        private readonly ApplicationDbContext _context;

        public SandooqService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<SandooqSummaryResponse>>> GetUserSandooqsAsync(string userId)
        {
            try
            {
                var sandooqs = await _context.Sandooqs
                    .Include(s => s.Creator)
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .Where(s => s.CreatorId == userId || s.Members.Any(m => m.Id == userId))
                    .ToListAsync();

                var response = sandooqs.Select(s => new SandooqSummaryResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    MonthlyPayment = s.MonthlyPayment,
                    MaxInvestmentPercentage = s.MaxInvestmentPercentage,
                    TotalBalance = s.GetBalance(),
                    AvailableBalance = s.GetAvailableBalance(),
                    TotalIncomes = s.GetTotalIncomes(),
                    TotalExpenses = s.GetTotalExpenses(),
                    RepaymentRate = s.GetRepaymentRate(),
                    MemberCount = s.Members.Count,
                    CreatorId = s.Creator.Id,
                    CategoryBreakdown = s.Categories.Select(c => new CategoryAmountDto
                    {
                        CategoryId = c.Id,
                        CategoryName = c.Name,
                        IsMainCategory = c.MainCategoryType.HasValue,
                        IsIncome = c.IsIncome,
                        Amount = s.GetTotalAmountByCategory(c.Id)
                    }).ToList()
                }).ToList();

                return new ApiResponse<List<SandooqSummaryResponse>>
                {
                    Success = true,
                    Data = response,
                    Message = "تم جلب الصناديق بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<SandooqSummaryResponse>>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب الصناديق",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<SandooqDetailsResponse>> GetSandooqDetailsAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Creator)
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Incomes).ThenInclude(i => i.Member)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Member)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<SandooqDetailsResponse>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                // Check if user has access to this sandooq
                if (sandooq.CreatorId != userId && !sandooq.Members.Any(m => m.Id == userId))
                {
                    return new ApiResponse<SandooqDetailsResponse>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var membersDetails = sandooq.Members.Select(m => new MemberSummaryDto
                {
                    Id = m.Id,
                    Name = m.FullName,
                    Email = m.Email ?? string.Empty,
                    Balance = sandooq.GetBalance(m.Id),
                    TotalIncomes = sandooq.GetTotalIncomes(m.Id),
                    TotalExpenses = sandooq.GetTotalExpenses(m.Id),
                    RepaymentRate = sandooq.GetRepaymentRate(m.Id),
                    IsVerified = true, // Firebase users are always verified
                    CategoryBreakdown = sandooq.Categories.Select(c => new CategoryAmountDto
                    {
                        CategoryId = c.Id,
                        CategoryName = c.Name,
                        IsMainCategory = c.MainCategoryType.HasValue,
                        IsIncome = c.IsIncome,
                        Amount = sandooq.GetTotalAmountByCategory(c.Id, m.Id)
                    }).ToList()
                }).ToList();

                var response = new SandooqDetailsResponse
                {
                    Id = sandooq.Id,
                    Name = sandooq.Name,
                    MonthlyPayment = sandooq.MonthlyPayment,
                    MaxInvestmentPercentage = sandooq.MaxInvestmentPercentage,
                    TotalBalance = sandooq.GetBalance(),
                    AvailableBalance = sandooq.GetAvailableBalance(),
                    TotalIncomes = sandooq.GetTotalIncomes(),
                    TotalExpenses = sandooq.GetTotalExpenses(),
                    RepaymentRate = sandooq.GetRepaymentRate(),
                    Incomes = sandooq.Incomes.ToList(),
                    Expenses = sandooq.Expenses.ToList(),
                    CreatorId = sandooq.Creator.Id,
                    Members = membersDetails,
                    Categories = sandooq.Categories.Select(c => new CategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        IsIncome = c.IsIncome,
                        IsRequireMember = c.IsRequireMember,
                        MainCategoryType = c.MainCategoryType?.ToString()
                    }).ToList(),
                    CategoryBreakdown = sandooq.Categories.Select(c => new CategoryAmountDto
                    {
                        CategoryId = c.Id,
                        CategoryName = c.Name,
                        IsMainCategory = c.MainCategoryType.HasValue,
                        IsIncome = c.IsIncome,
                        Amount = sandooq.GetTotalAmountByCategory(c.Id)
                    }).ToList()
                };

                return new ApiResponse<SandooqDetailsResponse>
                {
                    Success = true,
                    Data = response,
                    Message = "تم جلب تفاصيل الصندوق بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<SandooqDetailsResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب تفاصيل الصندوق",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<SandooqSummaryResponse>> CreateSandooqAsync(CreateSandooqRequest request, string userId)
        {
            try
            {
                var sandooq = new Sandooq
                {
                    CreatorId = userId,
                    Name = request.Name,
                    MonthlyPayment = request.MonthlyPayment,
                    MaxInvestmentPercentage = request.MaxInvestmentPercentage
                };

                // Create default categories
                var mainCategories = new List<Category>
                {
                    new Category { Name = "قسط", IsIncome = true, IsRequireMember = true, MainCategoryType = MainCategories.PYM, Sandooq = sandooq },
                    new Category { Name = "وديعة", IsIncome = true, IsRequireMember = true, MainCategoryType = MainCategories.DPI, Sandooq = sandooq },
                    new Category { Name = "سداد", IsIncome = true, IsRequireMember = true, MainCategoryType = MainCategories.PAY, Sandooq = sandooq },
                    new Category { Name = "عائد استثماري", IsIncome = true, IsRequireMember = false, MainCategoryType = MainCategories.IVI, Sandooq = sandooq },
                    new Category { Name = "سلفة", IsIncome = false, IsRequireMember = true, MainCategoryType = MainCategories.LON, Sandooq = sandooq },
                    new Category { Name = "سحب وديعة", IsIncome = false, IsRequireMember = true, MainCategoryType = MainCategories.DPE, Sandooq = sandooq },
                    new Category { Name = "سحب اصول", IsIncome = false, IsRequireMember = true, MainCategoryType = MainCategories.ALL, Sandooq = sandooq },
                    new Category { Name = "استثمار", IsIncome = false, IsRequireMember = false, MainCategoryType = MainCategories.IVE, Sandooq = sandooq },
                    new Category { Name = "زكاة", IsIncome = false, IsRequireMember = false, MainCategoryType = MainCategories.ZKH, Sandooq = sandooq }
                };

                sandooq.Categories = mainCategories;

                _context.Sandooqs.Add(sandooq);
                await _context.SaveChangesAsync();

                // Load the creator for response
                await _context.Entry(sandooq).Reference(s => s.Creator).LoadAsync();

                var response = new SandooqSummaryResponse
                {
                    Id = sandooq.Id,
                    Name = sandooq.Name,
                    MonthlyPayment = sandooq.MonthlyPayment,
                    MaxInvestmentPercentage = sandooq.MaxInvestmentPercentage,
                    TotalBalance = 0,
                    AvailableBalance = 0,
                    TotalIncomes = 0,
                    TotalExpenses = 0,
                    RepaymentRate = 100,
                    MemberCount = 0,
                    CreatorId = sandooq.Creator.FullName,
                    CategoryBreakdown = new List<CategoryAmountDto>()
                };

                return new ApiResponse<SandooqSummaryResponse>
                {
                    Success = true,
                    Data = response,
                    Message = "تمت اضافة الصندوق بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<SandooqSummaryResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إنشاء الصندوق",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<SandooqSummaryResponse>> UpdateSandooqAsync(int sandooqId, UpdateSandooqRequest request, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Creator)
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<SandooqSummaryResponse>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse<SandooqSummaryResponse>
                    {
                        Success = false,
                        Message = "غير مصرح لك بتعديل هذا الصندوق"
                    };
                }

                sandooq.Name = request.Name;
                sandooq.MonthlyPayment = request.MonthlyPayment;
                sandooq.MaxInvestmentPercentage = request.MaxInvestmentPercentage;

                await _context.SaveChangesAsync();

                var response = new SandooqSummaryResponse
                {
                    Id = sandooq.Id,
                    Name = sandooq.Name,
                    MonthlyPayment = sandooq.MonthlyPayment,
                    MaxInvestmentPercentage = sandooq.MaxInvestmentPercentage,
                    TotalBalance = sandooq.GetBalance(),
                    AvailableBalance = sandooq.GetAvailableBalance(),
                    TotalIncomes = sandooq.GetTotalIncomes(),
                    TotalExpenses = sandooq.GetTotalExpenses(),
                    RepaymentRate = sandooq.GetRepaymentRate(),
                    MemberCount = sandooq.Members.Count,
                    CreatorId = sandooq.Creator.FullName,
                    CategoryBreakdown = sandooq.Categories.Select(c => new CategoryAmountDto
                    {
                        CategoryId = c.Id,
                        CategoryName = c.Name,
                        IsMainCategory = c.MainCategoryType.HasValue,
                        IsIncome = c.IsIncome,
                        Amount = sandooq.GetTotalAmountByCategory(c.Id)
                    }).ToList()
                };

                return new ApiResponse<SandooqSummaryResponse>
                {
                    Success = true,
                    Data = response,
                    Message = "تم تحديث الصندوق بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<SandooqSummaryResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء تحديث الصندوق",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse> DeleteSandooqAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "غير مصرح لك بحذف هذا الصندوق"
                    };
                }

                _context.Sandooqs.Remove(sandooq);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "تم حذف الصندوق بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "حدث خطأ أثناء حذف الصندوق",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<List<MemberSummaryDto>>> GetSandooqMembersAsync(int sandooqId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Incomes).ThenInclude(i => i.Member)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Member)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<List<MemberSummaryDto>>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId && !sandooq.Members.Any(m => m.Id == userId))
                {
                    return new ApiResponse<List<MemberSummaryDto>>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var members = sandooq.Members.Select(m => new MemberSummaryDto
                {
                    Id = m.Id,
                    Name = m.FullName,
                    Email = m.Email ?? string.Empty,
                    Balance = sandooq.GetBalance(m.Id),
                    TotalIncomes = sandooq.GetTotalIncomes(m.Id),
                    TotalExpenses = sandooq.GetTotalExpenses(m.Id),
                    RepaymentRate = sandooq.GetRepaymentRate(m.Id),
                    IsVerified = true, // Firebase users are always verified
                    CategoryBreakdown = sandooq.Categories.Select(c => new CategoryAmountDto
                    {
                        CategoryId = c.Id,
                        CategoryName = c.Name,
                        IsMainCategory = c.MainCategoryType.HasValue,
                        IsIncome = c.IsIncome,
                        Amount = sandooq.GetTotalAmountByCategory(c.Id, m.Id)
                    }).ToList()
                }).ToList();

                return new ApiResponse<List<MemberSummaryDto>>
                {
                    Success = true,
                    Data = members,
                    Message = "تم جلب الأعضاء بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<MemberSummaryDto>>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب الأعضاء",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse> AddMemberAsync(int sandooqId, string memberEmail, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "غير مصرح لك بإضافة أعضاء لهذا الصندوق"
                    };
                }

                var member = await _context.ApplicationUsers.FirstOrDefaultAsync(u => u.Email == memberEmail);
                if (member == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "المستخدم غير موجود"
                    };
                }

                if (sandooq.Members.Any(m => m.Id == member.Id))
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "المستخدم عضو بالفعل في الصندوق"
                    };
                }

                sandooq.Members.Add(member);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "تم إضافة العضو بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إضافة العضو",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse> RemoveMemberAsync(int sandooqId, string memberId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "غير مصرح لك بإزالة أعضاء من هذا الصندوق"
                    };
                }

                var member = sandooq.Members.FirstOrDefault(m => m.Id == memberId);
                if (member == null)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = "العضو غير موجود في الصندوق"
                    };
                }

                sandooq.Members.Remove(member);
                await _context.SaveChangesAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "تم إزالة العضو بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "حدث خطأ أثناء إزالة العضو",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<MemberSummaryDto>> GetMemberDetailsAsync(int sandooqId, string memberId, string userId)
        {
            try
            {
                var sandooq = await _context.Sandooqs
                    .Include(s => s.Members)
                    .Include(s => s.Categories)
                    .Include(s => s.Incomes).ThenInclude(i => i.Category)
                    .Include(s => s.Incomes).ThenInclude(i => i.Member)
                    .Include(s => s.Expenses).ThenInclude(e => e.Category)
                    .Include(s => s.Expenses).ThenInclude(e => e.Member)
                    .FirstOrDefaultAsync(s => s.Id == sandooqId);

                if (sandooq == null)
                {
                    return new ApiResponse<MemberSummaryDto>
                    {
                        Success = false,
                        Message = "الصندوق غير موجود"
                    };
                }

                if (sandooq.CreatorId != userId)
                {
                    return new ApiResponse<MemberSummaryDto>
                    {
                        Success = false,
                        Message = "غير مصرح لك الدخول الى هذا الصندوق"
                    };
                }

                var member = sandooq.Members.FirstOrDefault(m => m.Id == memberId);
                if (member == null)
                {
                    return new ApiResponse<MemberSummaryDto>
                    {
                        Success = false,
                        Message = "العضو غير موجود في الصندوق"
                    };
                }

                var memberDetails = new MemberSummaryDto
                {
                    Id = member.Id,
                    Name = member.FullName,
                    Email = member.Email ?? string.Empty,
                    Balance = sandooq.GetBalance(member.Id),
                    TotalIncomes = sandooq.GetTotalIncomes(member.Id),
                    TotalExpenses = sandooq.GetTotalExpenses(member.Id),
                    RepaymentRate = sandooq.GetRepaymentRate(member.Id),
                    IsVerified = true, // Firebase users are always verified
                    CategoryBreakdown = sandooq.Categories.Select(c => new CategoryAmountDto
                    {
                        CategoryId = c.Id,
                        CategoryName = c.Name,
                        IsMainCategory = c.MainCategoryType.HasValue,
                        IsIncome = c.IsIncome,
                        Amount = sandooq.GetTotalAmountByCategory(c.Id, member.Id)
                    }).ToList()
                };

                return new ApiResponse<MemberSummaryDto>
                {
                    Success = true,
                    Data = memberDetails,
                    Message = "تم جلب تفاصيل العضو بنجاح"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<MemberSummaryDto>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب تفاصيل العضو",
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}

