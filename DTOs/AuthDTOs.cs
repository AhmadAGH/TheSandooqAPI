using System.ComponentModel.DataAnnotations;

namespace TheSandooqAPI.DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "يجب ادخال البريد الالكتروني")]
        [EmailAddress(ErrorMessage = "البريد الالكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب ادخال كلمة المرور")]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        [Required(ErrorMessage = "يجب ادخال الاسم")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب ادخال البريد الالكتروني")]
        [EmailAddress(ErrorMessage = "البريد الالكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب ادخال كلمة المرور")]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب ان تكون 6 احرف على الاقل")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب تأكيد كلمة المرور")]
        [Compare("Password", ErrorMessage = "كلمة المرور غير متطابقة")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expires { get; set; }
        public UserProfileResponse User { get; set; } = null!;
    }

    public class UserProfileResponse
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
    }

    public class UpdateProfileRequest
    {
        [Required(ErrorMessage = "يجب ادخال الاسم")]
        public string FullName { get; set; } = string.Empty;
    }

    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "يجب ادخال كلمة المرور الحالية")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب ادخال كلمة المرور الجديدة")]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب ان تكون 6 احرف على الاقل")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب تأكيد كلمة المرور الجديدة")]
        [Compare("NewPassword", ErrorMessage = "كلمة المرور غير متطابقة")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}


    public class FirebaseTokenRequest
    {
        [Required(ErrorMessage = "Firebase ID token is required")]
        public string IdToken { get; set; } = string.Empty;
    }

    public class FirebaseTokenResponse
    {
        public string IdToken { get; set; }
    }

