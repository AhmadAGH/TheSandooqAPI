using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheSandooqAPI.DTOs;
using TheSandooqAPI.Services;
using TheSandooqAPI.Extensions;

namespace TheSandooqAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SandooqsController : ControllerBase
    {
        private readonly ISandooqService _sandooqService;

        public SandooqsController(ISandooqService sandooqService)
        {
            _sandooqService = sandooqService;
        }

        private string GetCurrentUserId()
        {
            return User.GetUserId() ?? string.Empty;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<SandooqSummaryResponse>>>> GetSandooqs()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<List<SandooqSummaryResponse>>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.GetUserSandooqsAsync(userId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<SandooqDetailsResponse>>> GetSandooq(int id)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<SandooqDetailsResponse>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.GetSandooqDetailsAsync(id, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<SandooqSummaryResponse>>> CreateSandooq(CreateSandooqRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new ApiResponse<SandooqSummaryResponse>
                {
                    Success = false,
                    Message = "بيانات غير صحيحة",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<SandooqSummaryResponse>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.CreateSandooqAsync(request, userId);
            
            if (result.Success)
                return CreatedAtAction(nameof(GetSandooq), new { id = result.Data?.Id }, result);
            
            return BadRequest(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<SandooqSummaryResponse>>> UpdateSandooq(int id, UpdateSandooqRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new ApiResponse<SandooqSummaryResponse>
                {
                    Success = false,
                    Message = "بيانات غير صحيحة",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<SandooqSummaryResponse>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.UpdateSandooqAsync(id, request, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteSandooq(int id)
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

            var result = await _sandooqService.DeleteSandooqAsync(id, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpGet("{id}/members")]
        public async Task<ActionResult<ApiResponse<List<MemberSummaryDto>>>> GetSandooqMembers(int id)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<List<MemberSummaryDto>>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.GetSandooqMembersAsync(id, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpPost("{sandooqId}/members")]
        public async Task<ActionResult<ApiResponse>> AddMember(int sandooqId, [FromBody] AddMemberRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "بيانات غير صحيحة",
                    Errors = errors
                });
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.AddMemberAsync(sandooqId, request.UserEmail, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpDelete("{id}/members/{memberId}")]
        public async Task<ActionResult<ApiResponse>> RemoveMember(int id, string memberId)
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

            var result = await _sandooqService.RemoveMemberAsync(id, memberId, userId);
            
            if (!result.Success)
            {
                if (result.Message.Contains("غير موجود"))
                    return NotFound(result);
                if (result.Message.Contains("غير مصرح"))
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpGet("{id}/members/{memberId}")]
        public async Task<ActionResult<ApiResponse<MemberSummaryDto>>> GetMemberDetails(int id, string memberId)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ApiResponse<MemberSummaryDto>
                {
                    Success = false,
                    Message = "غير مصرح"
                });
            }

            var result = await _sandooqService.GetMemberDetailsAsync(id, memberId, userId);
            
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

    public class AddMemberRequest
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "يجب ادخال البريد الالكتروني")]
        [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "البريد الالكتروني غير صحيح")]
        public string UserEmail { get; set; } = string.Empty;
    }
}

