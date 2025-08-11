using TheSandooqAPI.DTOs;

namespace TheSandooqAPI.Services
{
    public interface ITransactionService
    {
        Task<ApiResponse<List<TransactionResponse>>> GetSandooqTransactionsAsync(int sandooqId, string userId);
        Task<ApiResponse<List<TransactionResponse>>> GetSandooqIncomesAsync(int sandooqId, string userId);
        Task<ApiResponse<List<TransactionResponse>>> GetSandooqExpensesAsync(int sandooqId, string userId);
        Task<ApiResponse<TransactionResponse>> AddIncomeAsync(int sandooqId, AddIncomeRequest request, string userId);
        Task<ApiResponse<TransactionResponse>> AddExpenseAsync(int sandooqId, AddExpenseRequest request, string userId);
        Task<ApiResponse> DeleteTransactionAsync(int transactionId, bool isIncome, string userId);
        Task<ApiResponse<CategoryDto>> AddCategoryAsync(int sandooqId, AddCategoryRequest request, string userId);
        Task<ApiResponse<List<CategoryDto>>> GetSandooqCategoriesAsync(int sandooqId, string userId);
    }
}

