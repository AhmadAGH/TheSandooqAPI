using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheSandooqAPI.DTOs;
using TheSandooqAPI.Services;
using TheSandooqAPI.Extensions;

namespace TheSandooqAPI.Controllers
{
    [ApiController]
    [Route("api/sandooqs/{sandooqId}/[controller]")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        private string GetCurrentUserId()
        {
            return User.GetUserId() ?? string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<TransactionResponse>>>> GetTransactions(int sandooqId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<List<TransactionResponse>>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.GetSandooqTransactionsAsync(sandooqId, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpGet("incomes")]
        public async Task<ActionResult<ApiResponse<List<TransactionResponse>>>> GetIncomes(int sandooqId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<List<TransactionResponse>>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.GetSandooqIncomesAsync(sandooqId, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpGet("expenses")]
        public async Task<ActionResult<ApiResponse<List<TransactionResponse>>>> GetExpenses(int sandooqId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<List<TransactionResponse>>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.GetSandooqExpensesAsync(sandooqId, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpPost("incomes")]
        public async Task<ActionResult<ApiResponse<TransactionResponse>>> AddIncome(int sandooqId, AddIncomeRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new ApiResponse<TransactionResponse>
                {
                    Success = false,
                    Message = "بيانات غير صحيحة",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<TransactionResponse>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.AddIncomeAsync(sandooqId, request, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetTransactions), new { sandooqId }, result);
        }

        [HttpPost("expenses")]
        public async Task<ActionResult<ApiResponse<TransactionResponse>>> AddExpense(int sandooqId, AddExpenseRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new ApiResponse<TransactionResponse>
                {
                    Success = false,
                    Message = "بيانات غير صحيحة",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<TransactionResponse>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.AddExpenseAsync(sandooqId, request, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetTransactions), new { sandooqId }, result);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetCategories(int sandooqId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<List<CategoryDto>>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.GetSandooqCategoriesAsync(sandooqId, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpPost("categories")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> AddCategory(int sandooqId, AddCategoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new ApiResponse<CategoryDto>
                {
                    Success = false,
                    Message = "بيانات غير صحيحة",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<CategoryDto>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.AddCategoryAsync(sandooqId, request, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetCategories), new { sandooqId }, result);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransactionManagementController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionManagementController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        private string GetCurrentUserId()
        {
            return User.GetUserId() ?? string.Empty;
        }

        [HttpDelete("incomes/{transactionId}")]
        public async Task<ActionResult<ApiResponse>> DeleteIncome(int transactionId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.DeleteTransactionAsync(transactionId, true, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpDelete("expenses/{transactionId}")]
        public async Task<ActionResult<ApiResponse>> DeleteExpense(int transactionId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _transactionService.DeleteTransactionAsync(transactionId, false, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }
    }
}

