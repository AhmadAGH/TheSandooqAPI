using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheSandooqAPI.DTOs;
using TheSandooqAPI.Services;
using TheSandooqAPI.Extensions;

namespace TheSandooqAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IFirebaseAuthService _firebaseAuthService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IFirebaseAuthService firebaseAuthService,
            ILogger<AuthController> logger)
        {
            _firebaseAuthService = firebaseAuthService;
            _logger = logger;
        }

        [HttpPost("verify-token")]
        public async Task<ActionResult<ApiResponse<UserProfileResponse>>> VerifyToken(FirebaseTokenRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                    return BadRequest(new ApiResponse<UserProfileResponse>
                    {
                        Success = false,
                        Message = "بيانات غير صحيحة",
                        Errors = errors
                    });
                }

                var firebaseToken = await _firebaseAuthService.VerifyIdTokenAsync(request.IdToken);
                var user = await _firebaseAuthService.GetOrCreateUserAsync(firebaseToken);

                var userProfile = new UserProfileResponse
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed
                };

                return Ok(new ApiResponse<UserProfileResponse>
                {
                    Success = true,
                    Data = userProfile,
                    Message = "تم التحقق من الرمز المميز بنجاح"
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Invalid Firebase token provided");
                return Unauthorized(new ApiResponse<UserProfileResponse>
                {
                    Success = false,
                    Message = "رمز مميز غير صالح"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying Firebase token");
                return StatusCode(500, new ApiResponse<UserProfileResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء التحقق من الرمز المميز",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetProfile()
        {
            try
            {
                if (!User.IsAuthenticated())
                {
                    return Unauthorized(new ApiResponse<UserProfileResponse>
                    {
                        Success = false,
                        Message = "غير مصرح"
                    });
                }

                var userId = User.GetUserId();
                var user = await _firebaseAuthService.GetUserByFirebaseUidAsync(userId!);
                
                if (user == null)
                {
                    return NotFound(new ApiResponse<UserProfileResponse>
                    {
                        Success = false,
                        Message = "المستخدم غير موجود"
                    });
                }

                var profile = new UserProfileResponse
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed
                };

                return Ok(new ApiResponse<UserProfileResponse>
                {
                    Success = true,
                    Data = profile,
                    Message = "تم جلب الملف الشخصي بنجاح"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile");
                return StatusCode(500, new ApiResponse<UserProfileResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء جلب الملف الشخصي",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserProfileResponse>>> UpdateProfile(UpdateProfileRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                    return BadRequest(new ApiResponse<UserProfileResponse>
                    {
                        Success = false,
                        Message = "بيانات غير صحيحة",
                        Errors = errors
                    });
                }

                if (!User.IsAuthenticated())
                {
                    return Unauthorized(new ApiResponse<UserProfileResponse>
                    {
                        Success = false,
                        Message = "غير مصرح"
                    });
                }

                var userId = User.GetUserId();
                var user = await _firebaseAuthService.GetUserByFirebaseUidAsync(userId!);
                
                if (user == null)
                {
                    return NotFound(new ApiResponse<UserProfileResponse>
                    {
                        Success = false,
                        Message = "المستخدم غير موجود"
                    });
                }

                user.FullName = request.FullName;
                await _firebaseAuthService.UpdateUserAsync(user);

                var profile = new UserProfileResponse
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    EmailConfirmed = user.EmailConfirmed
                };

                return Ok(new ApiResponse<UserProfileResponse>
                {
                    Success = true,
                    Data = profile,
                    Message = "تم تحديث الملف الشخصي بنجاح"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile");
                return StatusCode(500, new ApiResponse<UserProfileResponse>
                {
                    Success = false,
                    Message = "حدث خطأ أثناء تحديث الملف الشخصي",
                    Errors = new List<string> { ex.Message }
                });
            }
        }
    }
}

