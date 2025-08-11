using TheSandooqAPI.DTOs;
using TheSandooqAPI.Models;

namespace TheSandooqAPI.Services
{
    public interface ISandooqService
    {
        Task<ApiResponse<List<SandooqSummaryResponse>>> GetUserSandooqsAsync(string userId);
        Task<ApiResponse<SandooqDetailsResponse>> GetSandooqDetailsAsync(int sandooqId, string userId);
        Task<ApiResponse<SandooqSummaryResponse>> CreateSandooqAsync(CreateSandooqRequest request, string userId);
        Task<ApiResponse<SandooqSummaryResponse>> UpdateSandooqAsync(int sandooqId, UpdateSandooqRequest request, string userId);
        Task<ApiResponse> DeleteSandooqAsync(int sandooqId, string userId);
        Task<ApiResponse<List<MemberSummaryDto>>> GetSandooqMembersAsync(int sandooqId, string userId);
        Task<ApiResponse> AddMemberAsync(int sandooqId, string memberEmail, string userId);
        Task<ApiResponse> RemoveMemberAsync(int sandooqId, string memberId, string userId);
        Task<ApiResponse<MemberSummaryDto>> GetMemberDetailsAsync(int sandooqId, string memberId, string userId);
    }
}

